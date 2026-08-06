using FitTrack.Business.DTOs.Requests;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Business.Validators
{
    public class UpdateUserRequestValidator : AbstractValidator<UpdateUserRequest>
    {
        public UpdateUserRequestValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full Name is required.")
                .MaximumLength(100).WithMessage("Full Name must not exceed 100 characters.");

            RuleFor(x => x.BirthDay)
                .NotEmpty().WithMessage("Birthday is required.")
                .LessThan(DateTime.UtcNow).WithMessage("Birthday cannot be in the future.");

            RuleFor(x => x.FitnessLevel)
                .IsInEnum().WithMessage("Invalid fitness level.");

            RuleFor(x => x.Gender)
                .IsInEnum().WithMessage("Gender must be one of the following values: Male, Female, Other.");

            RuleFor(x => x.HeightCm)
                .NotEmpty().WithMessage("Height is required.")
                .GreaterThan(0).WithMessage("Height must be greater than 0 cm.")
                .LessThan(300).WithMessage("Height must be a valid value.");
        }
    }
}
