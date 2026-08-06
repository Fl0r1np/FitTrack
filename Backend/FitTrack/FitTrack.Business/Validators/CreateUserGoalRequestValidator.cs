using FitTrack.Business.DTOs.Requests;
using FluentValidation;
using System;

namespace FitTrack.Business.Validators
{
    public class CreateUserGoalRequestValidator : AbstractValidator<CreateUserGoalRequest>
    {
        public CreateUserGoalRequestValidator()
        {
            RuleFor(x => x.GoalType)
                .IsInEnum().WithMessage("Invalid goal type.");

            RuleFor(x => x.TargetWeightKg)
                .GreaterThan(0).WithMessage("Target weight must be greater than 0.")
                .LessThan(500).WithMessage("Target weight must be less than 500.");

            RuleFor(x => x.TargetDate)
                .GreaterThan(DateTime.UtcNow).WithMessage("Target date must be in the future.");
        }
    }
}
