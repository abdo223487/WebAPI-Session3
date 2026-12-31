namespace ClinicManagement.DTOs.Doctors
{
    public class DoctorDto
    {
        public int Id { get; set; }

        public string FullName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string Phone { get; set; } = null!;

        // Title as text: "Consultant", "Specialist", "Resident"
        public string Title { get; set; } = null!;

        public int YearsOfExperience { get; set; }

        public int ClinicId { get; set; }

        // Flattened from the Clinic: the client gets the name, not a nested entity
        public string ClinicName { get; set; } = null!;
    }
}
