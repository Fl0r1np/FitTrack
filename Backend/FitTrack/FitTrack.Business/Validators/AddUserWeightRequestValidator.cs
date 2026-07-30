using FitTrack.Business.DTOs.Requests;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Business.Validators
{
    public class AddUserWeightRequestValidator : AbstractValidator<AddUserWeightRequest>
    {
        public AddUserWeightRequestValidator()
        {
            RuleFor(x => x.WeightKg)
                .GreaterThan(0).WithMessage("Weight must be greater than 0.")
                .LessThan(500).WithMessage("Weight must be a valid value.");

            RuleFor(x => x.RecordedAt)
                .NotEmpty().WithMessage("Recorded date is required.")
                .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("Recorded date cannot be in the future.");

            RuleFor(x => x.Notes)
                .MaximumLength(500).WithMessage("Notes must not exceed 500 characters.");
        }
    }
}
