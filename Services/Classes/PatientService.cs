using AutoMapper;
using ClinicManagement.DTOs.Patients;
using ClinicManagement.Entities;
using ClinicManagement.Exceptions;
using ClinicManagement.Repositories.Interfaces;
using ClinicManagement.Services.Interfaces;

namespace ClinicManagement.Services.Classes
{
    public class PatientService : IPatientService
    {
        private readonly IGenericRepository<Patient> _patientRepository;
        private readonly IMapper _mapper;
        private readonly IAppointmentRepository _appointments;

        public PatientService(IGenericRepository<Patient> PatientRepository,IMapper mapper, IAppointmentRepository appointments)
        {
            _patientRepository = PatientRepository;
            _mapper = mapper;
            _appointments = appointments;
        }
        public async Task<PatientDto> CreateAsync(CreatePatientDto dto, CancellationToken ct = default)
        {
            if (await _patientRepository.AnyAsync(p => p.Phone == dto.Phone, ct))
                throw new ConflictException($"A Patient with the Phone '{dto.Phone}' already exists. ");

            var patient = _mapper.Map<Patient>(dto);

            await _patientRepository.AddAsync(patient, ct);

            return _mapper.Map<PatientDto>(patient);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var patient = await _patientRepository.GetById(id, ct);

            if (patient is null) return false;

            // Rule 3: a patient with appointments can't be removed
            if (await _appointments.AnyAsync(a => a.PatientId == id, ct))
                throw new ConflictException("The patient has appointments and can't be removed.");

            var result = await _patientRepository.DeleteAsync(patient, ct) > 0;

            return result;
        }

        public async Task<IEnumerable<PatientDto>> GetAllAsync(CancellationToken ct = default)
        {
            var patients = await _patientRepository.GetAllAsync(ct);

            return _mapper.Map<IEnumerable<PatientDto>>(patients);
        }

        public async Task<PatientDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var patient = await _patientRepository.GetById(id, ct);

            if (patient is null) return null;

            return _mapper.Map<PatientDto>(patient);
        }

        public async Task<bool> UpdateAsync(int id, UpdatePatientDto dto, CancellationToken ct = default)
        {
            var patient = await _patientRepository.GetById(id, ct);

            if(patient is null) return false;

            // another patient must not already use this phone
            if (await _patientRepository.AnyAsync(p => p.Phone == dto.Phone && p.Id != id, ct))
                throw new ConflictException($"A Patient with the Phone '{dto.Phone}' already exists. ");

            _mapper.Map(dto, patient);

            await _patientRepository.UpdateAsync(patient, ct);

            return true;
        }
    }
}
