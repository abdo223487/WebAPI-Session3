using ClinicApi.Models;

namespace ClinicApi.Data;

// In-memory storage: data is lost when the app stops.
public class ClinicStore
{
    private int _patientId, _doctorId, _appointmentId, _clinicId;

    public Dictionary<int, Clinic> Clinics { get; } = [];
    public Dictionary<int, Patient> Patients { get; } = [];
    public Dictionary<int, Doctor> Doctors { get; } = [];
    public Dictionary<int, Appointment> Appointments { get; } = [];

    public int NextClinicId() => ++_clinicId;
    public int NextPatientId() => ++_patientId;
    public int NextDoctorId() => ++_doctorId;
    public int NextAppointmentId() => ++_appointmentId;
}
