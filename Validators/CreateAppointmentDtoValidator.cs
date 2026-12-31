using ClinicManagement.DTOs.Appointments;
using FluentValidation;

namespace ClinicManagement.Validators
{
    public class CreateAppointmentDtoValidator : AbstractValidator<CreateAppointmentDto>
    {
        public CreateAppointmentDtoValidator()
        {
            RuleFor(x => x.PatientId).GreaterThan(0);
            RuleFor(x => x.DoctorId).GreaterThan(0);
            RuleFor(x => x.StartTime)
                .Must(t => t > DateTime.Now).WithMessage("Start time must be in the future.");
            RuleFor(x => x.DurationMinutes)
                .Must(d => d is 15 or 30 or 45 or 60).WithMessage("Use 15, 30, 45 or 60 minutes.");
        }
    }
}
