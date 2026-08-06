using FitTrack.Business.DTOs.Requests;
using FitTrack.Domain.Enums;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Business.Validators
{
    public class RegisterUserRequestValidator : AbstractValidator<RegisterUserRequest>
    {

        public RegisterUserRequestValidator()
        {
            // Email Rules
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("A valid email is required.");

            // Password Rules
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.")
                .MinimumLength(8).WithMessage("Password must be at least 8 characters long.")
                .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
                .Matches("[0-9]").WithMessage("Password must contain at least one number.")
                .Matches("[^a-zA-Z0-9]").WithMessage("Passwords must have at least one non alphanumeric character.");

            // Full Name Rules
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full name is required.")
                .MaximumLength(100).WithMessage("Full Name must not exceed 100 characters.");

            // Birthday Rules
            RuleFor(x => x.BirthDay)
                .NotEmpty().WithMessage("Birthday is required.")
                .LessThan(DateTime.Now).WithMessage("Birthday cannot be in the future.");

            // Gender Rules
            RuleFor(x => x.Gender)
                .IsInEnum().WithMessage("Gender must be one of the following values: Male, Female, Other.");

            // Weight Rules
            RuleFor(x => x.WeightKg)
                .NotEmpty().WithMessage("Weight is required.")
                .GreaterThan(0).WithMessage("Weight must be greater than 0 kg.")
                .LessThan(500).WithMessage("Weight must be a valid value.");

            // Height Rules
            RuleFor(x => x.HeightCm)
                .NotEmpty().WithMessage("Height is required.")
                .GreaterThan(0).WithMessage("Height must be greater than 0 cm.")
                .LessThan(300).WithMessage("Height must be a valid value.");

            // Fitness Level Rules
            RuleFor(x => x.FitnessLevel)
                .IsInEnum().WithMessage("Invalid fitness level.");

        }
    }
}
