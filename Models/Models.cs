namespace ClinicApi.Models;

public enum AppointmentStatus { Scheduled, Completed, Cancelled, NoShow }

public enum Gender { Male = 1, Female = 2 }

public class Clinic
{
    public int Id { get; init; }
    public required string Name { get; set; }
    public bool IsActive { get; set; } = true;
}

public class Patient
{
    public int Id { get; init; }
    public required string FullName { get; init; }
    public required string Phone { get; init; }
    public string? Email { get; init; }
    public DateOnly DateOfBirth { get; init; }
    public Gender Gender { get; init; }
}

public class Doctor
{
    public int Id { get; init; }
    public required string Name { get; set; }

    public int ClinicId { get; init; }

    // Soft delete: old appointments still point to this doctor.
    public bool IsDeleted { get; set; }
}

public class Appointment
{
    public int Id { get; init; }
    public int PatientId { get; init; }
    public int DoctorId { get; init; }
    public DateTimeOffset StartTime { get; init; }
    public DateTimeOffset EndTime { get; init; }
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;

    // Back-to-back appointments (10:00-10:30, 10:30-11:00) do not overlap.
    public bool Overlaps(DateTimeOffset start, DateTimeOffset end) => StartTime < end && start < EndTime;
}
