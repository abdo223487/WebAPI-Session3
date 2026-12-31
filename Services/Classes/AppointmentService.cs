using AutoMapper;
using ClinicManagement.DTOs.Appointments;
using ClinicManagement.Entities;
using ClinicManagement.Entities.Enums;
using ClinicManagement.Exceptions;
using ClinicManagement.Repositories.Interfaces;
using ClinicManagement.Services.Interfaces;

namespace ClinicManagement.Services.Classes
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _appointments;
        private readonly IGenericRepository<Doctor> _doctors;
        private readonly IGenericRepository<Patient> _patients;
        private readonly IGenericRepository<Clinic> _clinics;
        private readonly IMapper _mapper;

        public AppointmentService(IAppointmentRepository appointments, IGenericRepository<Doctor> doctors,
            IGenericRepository<Patient> patients, IGenericRepository<Clinic> clinics, IMapper mapper)
        {
            _appointments = appointments;
            _doctors = doctors;
            _patients = patients;
            _clinics = clinics;
            _mapper = mapper;
        }

        public async Task<IEnumerable<AppointmentDto>> SearchAsync(int? doctorId, DateOnly? date, CancellationToken ct = default)
        {
            var list = await _appointments.SearchAsync(doctorId, null, date, ct);
            return _mapper.Map<IEnumerable<AppointmentDto>>(list);
        }

        public async Task<AppointmentDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var appointment = await _appointments.GetById(id, ct);
            return appointment is null ? null : _mapper.Map<AppointmentDto>(appointment);
        }

        // The checks and the insert run together, so two requests can't both pass
        public Task<AppointmentDto> CreateAsync(CreateAppointmentDto dto, CancellationToken ct = default) =>
            _appointments.WithBookingLockAsync(() => BookAsync(dto, ct), ct);

        private async Task<AppointmentDto> BookAsync(CreateAppointmentDto dto, CancellationToken ct)
        {
            var doctor = await _doctors.GetById(dto.DoctorId, ct)
                ?? throw new AppException($"Doctor {dto.DoctorId} does not exist.", StatusCodes.Status400BadRequest);

            if (await _patients.GetById(dto.PatientId, ct) is null)
                throw new AppException($"Patient {dto.PatientId} does not exist.", StatusCodes.Status400BadRequest);

            if (!await _clinics.AnyAsync(c => c.Id == doctor.ClinicId && c.IsActive, ct))
                throw new ConflictException("The clinic is not active.");

            var start = dto.StartTime;
            var end = start.AddMinutes(dto.DurationMinutes);

            if (await _appointments.AnyAsync(a => a.DoctorId == dto.DoctorId
                    && a.Status == AppointmentStatus.Scheduled && a.StartTime < end && start < a.EndTime, ct))
                throw new ConflictException("The doctor already has an appointment at this time.");

            // Rule 1: no double booking for patients
            if (await _appointments.AnyAsync(a => a.PatientId == dto.PatientId
                    && a.Status == AppointmentStatus.Scheduled && a.StartTime < end && start < a.EndTime, ct))
                throw new ConflictException("The patient already has an appointment at this time.");

            var appointment = new Appointment
            {
                PatientId = dto.PatientId,
                DoctorId = dto.DoctorId,
                StartTime = start,
                EndTime = end
            };
            await _appointments.AddAsync(appointment, ct);

            return _mapper.Map<AppointmentDto>(appointment);
        }

        public Task<bool> CancelAsync(int id, CancellationToken ct = default) =>
            ChangeStatusAsync(id, AppointmentStatus.Cancelled, ct);

        public Task<bool> CompleteAsync(int id, CancellationToken ct = default) =>
            ChangeStatusAsync(id, AppointmentStatus.Completed, ct);

        // Rule 2: patient history
        public async Task<IEnumerable<AppointmentDto>?> GetPatientHistoryAsync(int patientId, CancellationToken ct = default)
        {
            if (await _patients.GetById(patientId, ct) is null) return null;

            var list = await _appointments.SearchAsync(null, patientId, null, ct);
            return _mapper.Map<IEnumerable<AppointmentDto>>(list);
        }

        private async Task<bool> ChangeStatusAsync(int id, AppointmentStatus status, CancellationToken ct)
        {
            var appointment = await _appointments.GetById(id, ct);

            if (appointment is null) return false;

            if (appointment.Status != AppointmentStatus.Scheduled)
                throw new ConflictException($"The appointment is already {appointment.Status}.");

            if (status == AppointmentStatus.Cancelled && appointment.StartTime <= DateTime.Now)
                throw new ConflictException("Too late to cancel.");

            appointment.Status = status;
            await _appointments.UpdateAsync(appointment, ct);
            return true;
        }
    }
}
