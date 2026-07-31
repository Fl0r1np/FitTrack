using FitTrack.Business.DTOs.Requests;
using FitTrack.Domain.Enums;
using FluentValidation;

namespace FitTrack.Business.Validators
{
    public class UpdateUserGoalStatusRequestValidator : AbstractValidator<UpdateUserGoalStatusRequest>
    {
        public UpdateUserGoalStatusRequestValidator()
        {
            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Invalid status type.")
                .Must(s => s == UserGoalStatus.Achieved || s == UserGoalStatus.Abandoned)
                .WithMessage("Only Achieved or Abandoned statuses are allowed for updates.");

            RuleFor(x => x.Notes)
                .MaximumLength(500).WithMessage("Notes must not exceed 500 characters.");
        }
    }
}
