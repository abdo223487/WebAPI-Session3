using ClinicApi.Data;
using ClinicApi.Dtos;
using ClinicApi.Models;

namespace ClinicApi.Services;

public class ClinicService(ClinicStore store, TimeProvider clock)
{
    // One lock makes "check then write" atomic, so two parallel requests can't double book.
    private readonly Lock _lock = new();

    public List<Patient> GetPatients()
    {
        lock (_lock) return [.. store.Patients.Values];
    }

    public Patient? GetPatient(int id)
    {
        lock (_lock) return store.Patients.GetValueOrDefault(id);
    }

    public Result<Patient> AddPatient(CreatePatientDto dto)
    {
        lock (_lock)
        {
            if (store.Patients.Values.Any(p => p.Phone == dto.Phone))
                return Result<Patient>.Fail(Error.Conflict, "Phone is already registered.");

            var patient = new Patient
            {
                Id = store.NextPatientId(), FullName = dto.FullName, Phone = dto.Phone,
                Email = dto.Email, DateOfBirth = dto.DateOfBirth, Gender = dto.Gender
            };
            store.Patients.Add(patient.Id, patient);
            return Result<Patient>.Ok(patient);
        }
    }

    public Clinic? GetClinic(int id)
    {
        lock (_lock) return store.Clinics.GetValueOrDefault(id);
    }

    public Result<Clinic> AddClinic(string name)
    {
        lock (_lock)
        {
            if (store.Clinics.Values.Any(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                return Result<Clinic>.Fail(Error.Conflict, "Clinic name already exists.");

            var clinic = new Clinic { Id = store.NextClinicId(), Name = name };
            store.Clinics.Add(clinic.Id, clinic);
            return Result<Clinic>.Ok(clinic);
        }
    }

    public Result<Clinic> SetClinicStatus(int id, bool isActive)
    {
        lock (_lock)
        {
            if (!store.Clinics.TryGetValue(id, out var clinic))
                return Result<Clinic>.Fail(Error.NotFound, "Clinic not found.");

            clinic.IsActive = isActive;
            return Result<Clinic>.Ok(clinic);
        }
    }

    public List<Doctor> GetDoctors()
    {
        lock (_lock) return [.. store.Doctors.Values.Where(d => !d.IsDeleted)];
    }

    public Doctor? GetDoctor(int id)
    {
        lock (_lock) return FindDoctor(id);
    }

    public Result<Doctor> AddDoctor(CreateDoctorDto dto)
    {
        lock (_lock)
        {
            if (!store.Clinics.ContainsKey(dto.ClinicId))
                return Result<Doctor>.Fail(Error.Invalid, "Clinic does not exist.");

            var doctor = new Doctor { Id = store.NextDoctorId(), Name = dto.FullName, ClinicId = dto.ClinicId };
            store.Doctors.Add(doctor.Id, doctor);
            return Result<Doctor>.Ok(doctor);
        }
    }

    public List<Appointment> SearchAppointments(int? doctorId, DateOnly? date)
    {
        lock (_lock)
            return [.. store.Appointments.Values
                .Where(a => doctorId is null || a.DoctorId == doctorId)
                .Where(a => date is null || DateOnly.FromDateTime(a.StartTime.DateTime) == date)
                .OrderBy(a => a.StartTime)];
    }

    public Appointment? GetAppointment(int id)
    {
        lock (_lock) return store.Appointments.GetValueOrDefault(id);
    }

    public Result<Appointment> Book(CreateAppointmentDto request)
    {
        lock (_lock)
        {
            if (FindDoctor(request.DoctorId) is not { } doctor)
                return Result<Appointment>.Fail(Error.Invalid, "Doctor does not exist.");
            if (!store.Patients.ContainsKey(request.PatientId))
                return Result<Appointment>.Fail(Error.Invalid, "Patient does not exist.");
            if (!store.Clinics[doctor.ClinicId].IsActive)
                return Result<Appointment>.Fail(Error.Conflict, "Clinic is not active.");

            var end = request.StartTime.AddMinutes(request.DurationMinutes);
            var overlapping = store.Appointments.Values
                .Where(a => a.Status == AppointmentStatus.Scheduled && a.Overlaps(request.StartTime, end))
                .ToList();

            if (overlapping.Any(a => a.DoctorId == request.DoctorId))
                return Result<Appointment>.Fail(Error.Conflict, "Doctor already has an appointment at this time.");
            // Rule 1: no double booking for patients.
            if (overlapping.Any(a => a.PatientId == request.PatientId))
                return Result<Appointment>.Fail(Error.Conflict, "Patient already has an appointment at this time.");

            var appointment = new Appointment
            {
                Id = store.NextAppointmentId(),
                PatientId = request.PatientId,
                DoctorId = request.DoctorId,
                StartTime = request.StartTime,
                EndTime = end
            };
            store.Appointments.Add(appointment.Id, appointment);
            return Result<Appointment>.Ok(appointment);
        }
    }

    public Result<Appointment> ChangeStatus(int id, AppointmentStatus status)
    {
        lock (_lock)
        {
            if (!store.Appointments.TryGetValue(id, out var appointment))
                return Result<Appointment>.Fail(Error.NotFound, "Appointment not found.");
            if (appointment.Status != AppointmentStatus.Scheduled)
                return Result<Appointment>.Fail(Error.Conflict, "This status is final.");
            if (status == AppointmentStatus.Cancelled && appointment.StartTime <= clock.GetUtcNow())
                return Result<Appointment>.Fail(Error.Conflict, "Too late to cancel.");

            appointment.Status = status;
            return Result<Appointment>.Ok(appointment);
        }
    }

    // Rule 2: patient history.
    public Result<List<Appointment>> GetPatientHistory(int patientId)
    {
        lock (_lock)
        {
            if (!store.Patients.ContainsKey(patientId))
                return Result<List<Appointment>>.Fail(Error.NotFound, "Patient not found.");

            return Result<List<Appointment>>.Ok(
                [.. store.Appointments.Values.Where(a => a.PatientId == patientId).OrderBy(a => a.StartTime)]);
        }
    }

    // Rule 3: a patient with any appointment can't be removed.
    public Result<bool> DeletePatient(int id)
    {
        lock (_lock)
        {
            if (!store.Patients.ContainsKey(id))
                return Result<bool>.Fail(Error.NotFound, "Patient not found.");
            if (store.Appointments.Values.Any(a => a.PatientId == id))
                return Result<bool>.Fail(Error.Conflict, "Patient has appointments and can't be removed.");

            store.Patients.Remove(id);
            return Result<bool>.Ok(true);
        }
    }

    // Rule 4: a doctor with upcoming (Scheduled, not yet ended) appointments can't be removed.
    public Result<bool> DeleteDoctor(int id)
    {
        lock (_lock)
        {
            if (FindDoctor(id) is not { } doctor)
                return Result<bool>.Fail(Error.NotFound, "Doctor not found.");

            var now = clock.GetUtcNow();
            if (store.Appointments.Values.Any(a =>
                    a.DoctorId == id && a.Status == AppointmentStatus.Scheduled && a.EndTime > now))
                return Result<bool>.Fail(Error.Conflict, "Doctor has upcoming appointments and can't be removed.");

            doctor.IsDeleted = true;
            return Result<bool>.Ok(true);
        }
    }

    private Doctor? FindDoctor(int id) =>
        store.Doctors.TryGetValue(id, out var doctor) && !doctor.IsDeleted ? doctor : null;
}
