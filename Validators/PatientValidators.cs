using ClinicManagement.DTOs.Patients;
using FluentValidation;

namespace ClinicManagement.Validators
{
    public class CreatePatientDtoValidator : AbstractValidator<CreatePatientDto>
    {
        public CreatePatientDtoValidator()
        {
            RuleFor(x => x.FullName).NotEmpty().Length(3, 100);
            RuleFor(x => x.Phone).NotEmpty()
                .Matches(@"^01[0125][0-9]{8}$").WithMessage("Enter a valid Egyptian mobile number.");
            RuleFor(x => x.Email).EmailAddress().MaximumLength(100)
                .When(x => !string.IsNullOrEmpty(x.Email));
            RuleFor(x => x.DateOfBirth).NotEmpty()
                .Must(d => d <= DateOnly.FromDateTime(DateTime.Today))
                .WithMessage("Date of birth can't be in the future.");
            RuleFor(x => x.Gender).IsInEnum();
        }
    }

    public class UpdatePatientDtoValidator : AbstractValidator<UpdatePatientDto>
    {
        public UpdatePatientDtoValidator()
        {
            RuleFor(x => x.FullName).NotEmpty().Length(3, 100);
            RuleFor(x => x.Phone).NotEmpty()
                .Matches(@"^01[0125][0-9]{8}$").WithMessage("Enter a valid Egyptian mobile number.");
            RuleFor(x => x.Email).EmailAddress().MaximumLength(100)
                .When(x => !string.IsNullOrEmpty(x.Email));
            RuleFor(x => x.DateOfBirth).NotEmpty()
                .Must(d => d <= DateOnly.FromDateTime(DateTime.Today))
                .WithMessage("Date of birth can't be in the future.");
            RuleFor(x => x.Gender).IsInEnum();
        }
    }
}
