using AutoMapper;
using ClinicManagement.DTOs.Doctors;
using ClinicManagement.Entities;
using ClinicManagement.Entities.Enums;
using ClinicManagement.Exceptions;
using ClinicManagement.Repositories.Interfaces;
using ClinicManagement.Services.Interfaces;

namespace ClinicManagement.Services.Classes
{
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _doctorRepository;
        private readonly IGenericRepository<Clinic> _clinicRepository;
        private readonly IMapper _mapper;
        private readonly IAppointmentRepository _appointments;

        public DoctorService(IDoctorRepository doctorRepository, IGenericRepository<Clinic> clinicRepository, IMapper mapper, IAppointmentRepository appointments)
        {
            _doctorRepository = doctorRepository;
            _clinicRepository = clinicRepository;
            _mapper = mapper;
            _appointments = appointments;
        }

        public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
        {
            var doctors = await _doctorRepository.GetAllWithClinicAsync(ct);

            return _mapper.Map<IEnumerable<DoctorDto>>(doctors);
        }

        public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetByIdWithClinicAsync(id, ct);

            return _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<DoctorDto?> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default)
        {
            // The doctor must belong to an existing clinic
            var clinic = await _clinicRepository.GetById(dto.ClinicId, ct);

            if (clinic is null) return null;

            if (await _doctorRepository.AnyAsync(d => d.Email == dto.Email || d.Phone == dto.Phone, ct))
                throw new ConflictException("Another doctor already uses this email or phone.");

            var doctor = _mapper.Map<Doctor>(dto);

            await _doctorRepository.AddAsync(doctor, ct);

            doctor.Clinic = clinic;

            return _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetById(id, ct);

            if (doctor is null) return false;

            if (await _clinicRepository.GetById(dto.ClinicId, ct) is null) return false;

            if (await _doctorRepository.AnyAsync(d => d.Id != id && (d.Email == dto.Email || d.Phone == dto.Phone), ct))
                throw new ConflictException("Another doctor already uses this email or phone.");

            _mapper.Map(dto, doctor);

            var result = await _doctorRepository.UpdateAsync(doctor, ct) > 0;

            return result;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetById(id, ct);

            if (doctor is null) return false;

            // Rule 4: a doctor with upcoming appointments can't be removed
            var now = DateTime.Now;
            if (await _appointments.AnyAsync(a => a.DoctorId == id
                    && a.Status == AppointmentStatus.Scheduled && a.EndTime > now, ct))
                throw new ConflictException("The doctor has upcoming appointments and can't be removed.");

            // Old appointments still point to the doctor, so only hide him (soft delete)
            if (await _appointments.AnyAsync(a => a.DoctorId == id, ct))
            {
                doctor.IsDeleted = true;
                return await _doctorRepository.UpdateAsync(doctor, ct) > 0;
            }

            var result = await _doctorRepository.DeleteAsync(doctor, ct) > 0;

            return result;
        }
    }
}
