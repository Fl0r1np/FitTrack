using FitTrack.Business.DTOs.Requests;
using FluentValidation;

namespace FitTrack.Business.Validators
{
    public class AddCalorieLogRequestValidator : AbstractValidator<AddCalorieLogRequest>
    {
        public AddCalorieLogRequestValidator()
        {
            RuleFor(x => x.CaloriesKcal)
                .GreaterThan(0).WithMessage("Calories must be greater than 0.")
                .LessThan(10000).WithMessage("Calories must be less than 10000.");

            RuleFor(x => x.Notes)
                .MaximumLength(500).WithMessage("Notes cannot exceed 500 characters.");
        }
    }
}
