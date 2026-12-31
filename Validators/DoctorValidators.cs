using ClinicManagement.DTOs.Doctors;
using FluentValidation;

namespace ClinicManagement.Validators
{
    public class CreateDoctorDtoValidator : AbstractValidator<CreateDoctorDto>
    {
        public CreateDoctorDtoValidator()
        {
            RuleFor(x => x.FullName).NotEmpty().Length(3, 100);
            RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(100);
            RuleFor(x => x.Phone).NotEmpty()
                .Matches(@"^01[0125][0-9]{8}$").WithMessage("Enter a valid Egyptian mobile number.");
            RuleFor(x => x.Title).IsInEnum();
            RuleFor(x => x.YearsOfExperience).InclusiveBetween(0, 60);
            RuleFor(x => x.ClinicId).GreaterThan(0);
        }
    }

    public class UpdateDoctorDtoValidator : AbstractValidator<UpdateDoctorDto>
    {
        public UpdateDoctorDtoValidator()
        {
            RuleFor(x => x.FullName).NotEmpty().Length(3, 100);
            RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(100);
            RuleFor(x => x.Phone).NotEmpty()
                .Matches(@"^01[0125][0-9]{8}$").WithMessage("Enter a valid Egyptian mobile number.");
            RuleFor(x => x.Title).IsInEnum();
            RuleFor(x => x.YearsOfExperience).InclusiveBetween(0, 60);
            RuleFor(x => x.ClinicId).GreaterThan(0);
        }
    }
}
