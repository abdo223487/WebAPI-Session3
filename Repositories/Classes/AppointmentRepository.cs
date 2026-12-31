using ClinicManagement.Contexts;
using ClinicManagement.Entities;
using ClinicManagement.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement.Repositories.Classes
{
    public class AppointmentRepository : GenericRepository<Appointment>, IAppointmentRepository
    {
        public AppointmentRepository(ClinicDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<T> WithBookingLockAsync<T>(Func<Task<T>> action, CancellationToken ct = default)
        {
            await using var transaction = await _dbContext.Database.BeginTransactionAsync(ct);

            // SQL Server application lock, released automatically when the transaction ends
            await _dbContext.Database.ExecuteSqlRawAsync("""
                DECLARE @result int;
                EXEC @result = sp_getapplock @Resource = 'appointment-booking',
                     @LockMode = 'Exclusive', @LockTimeout = 10000;
                IF @result < 0 THROW 50000, 'Could not get the booking lock.', 1;
                """, ct);

            var value = await action();

            await transaction.CommitAsync(ct);
            return value;
        }

        public async Task<IEnumerable<Appointment>> SearchAsync(int? doctorId, int? patientId, DateOnly? date, CancellationToken ct = default)
        {
            var query = _set.AsNoTracking();

            if (doctorId is not null) query = query.Where(a => a.DoctorId == doctorId);
            if (patientId is not null) query = query.Where(a => a.PatientId == patientId);
            if (date is not null)
            {
                var from = date.Value.ToDateTime(TimeOnly.MinValue);
                var to = from.AddDays(1);
                query = query.Where(a => a.StartTime >= from && a.StartTime < to);
            }

            return await query.OrderBy(a => a.StartTime).ToListAsync(ct);
        }
    }
}
