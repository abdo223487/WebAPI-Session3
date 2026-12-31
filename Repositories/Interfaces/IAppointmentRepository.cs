using ClinicManagement.Entities;

namespace ClinicManagement.Repositories.Interfaces
{
    public interface IAppointmentRepository : IGenericRepository<Appointment>
    {
        // Runs the action in a transaction, one booking at a time
        Task<T> WithBookingLockAsync<T>(Func<Task<T>> action, CancellationToken ct = default);

        Task<IEnumerable<Appointment>> SearchAsync(int? doctorId, int? patientId, DateOnly? date, CancellationToken ct = default);
    }
}
