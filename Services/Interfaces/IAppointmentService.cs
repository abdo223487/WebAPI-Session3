using ClinicManagement.DTOs.Appointments;

namespace ClinicManagement.Services.Interfaces
{
    public interface IAppointmentService
    {
        Task<IEnumerable<AppointmentDto>> SearchAsync(int? doctorId, DateOnly? date, CancellationToken ct = default);
        Task<AppointmentDto?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<AppointmentDto> CreateAsync(CreateAppointmentDto dto, CancellationToken ct = default);

        // false => the appointment does not exist
        Task<bool> CancelAsync(int id, CancellationToken ct = default);
        Task<bool> CompleteAsync(int id, CancellationToken ct = default);

        // null => the patient does not exist
        Task<IEnumerable<AppointmentDto>?> GetPatientHistoryAsync(int patientId, CancellationToken ct = default);
    }
}
