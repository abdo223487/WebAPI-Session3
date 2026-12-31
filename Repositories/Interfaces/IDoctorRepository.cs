using ClinicManagement.Entities;

namespace ClinicManagement.Repositories.Interfaces
{
    public interface IDoctorRepository : IGenericRepository<Doctor>
    {
        // Same as GetAllAsync / GetById, but with the Clinic loaded (needed for ClinicName)
        Task<IEnumerable<Doctor>> GetAllWithClinicAsync(CancellationToken ct = default);

        Task<Doctor?> GetByIdWithClinicAsync(int id, CancellationToken ct = default);
    }
}
