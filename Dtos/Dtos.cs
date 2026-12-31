using ClinicApi.Models;

namespace ClinicApi.Dtos;

public record CreateClinicDto(string Name);
public record CreateDoctorDto(string FullName, int ClinicId);
public record CreatePatientDto(string FullName, string Phone, string? Email, DateOnly DateOfBirth, Gender Gender);
public record CreateAppointmentDto(int PatientId, int DoctorId, DateTimeOffset StartTime, int DurationMinutes);
