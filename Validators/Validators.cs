using ClinicApi.Dtos;
using FluentValidation;

namespace ClinicApi.Validators;

public class CreateClinicDtoValidator : AbstractValidator<CreateClinicDto>
{
    public CreateClinicDtoValidator() => RuleFor(x => x.Name).NotEmpty().Length(3, 100);
}

public class CreateDoctorDtoValidator : AbstractValidator<CreateDoctorDto>
{
    public CreateDoctorDtoValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().Length(3, 100);
        RuleFor(x => x.ClinicId).GreaterThan(0);
    }
}

public class CreatePatientDtoValidator : AbstractValidator<CreatePatientDto>
{
    public CreatePatientDtoValidator(TimeProvider clock)
    {
        RuleFor(x => x.FullName).NotEmpty().Length(3, 100);
        RuleFor(x => x.Phone).NotEmpty()
            .Matches(@"^01[0125][0-9]{8}$").WithMessage("Enter a valid Egyptian mobile number.");
        RuleFor(x => x.Email).EmailAddress().When(x => !string.IsNullOrEmpty(x.Email));
        RuleFor(x => x.DateOfBirth)
            .NotEmpty()
            .Must(d => d <= DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime))
            .WithMessage("Date of birth can't be in the future.");
        RuleFor(x => x.Gender).IsInEnum();
    }
}

public class CreateAppointmentDtoValidator : AbstractValidator<CreateAppointmentDto>
{
    public CreateAppointmentDtoValidator(TimeProvider clock)
    {
        RuleFor(x => x.PatientId).GreaterThan(0);
        RuleFor(x => x.DoctorId).GreaterThan(0);
        RuleFor(x => x.StartTime)
            .Must(t => t > clock.GetUtcNow()).WithMessage("Start time must be in the future.");
        RuleFor(x => x.DurationMinutes)
            .Must(d => d is 15 or 30 or 45 or 60).WithMessage("Use 15, 30, 45 or 60 minutes.");
    }
}
