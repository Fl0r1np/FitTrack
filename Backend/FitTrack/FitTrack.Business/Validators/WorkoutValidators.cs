using FitTrack.Business.DTOs.Requests;
using FluentValidation;

namespace FitTrack.Business.Validators
{
    public class CreateWorkoutPlanRequestValidator : AbstractValidator<CreateWorkoutPlanRequest>
    {
        public CreateWorkoutPlanRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Workout plan name is required.")
                .MaximumLength(100).WithMessage("Workout plan name should have at most 100 characters. ");
            RuleFor(x => x.Description)
                .MaximumLength(1000).WithMessage("Workout plan name should have at most 1000 characters. ");
            RuleFor(x => x.Category)
                .IsInEnum().WithMessage("Workout plan category is not a valid category.");
            RuleFor(x => x.DifficultyLevel)
                .InclusiveBetween(1, 5).WithMessage("Workout plan difficulty should be between 1 and 5.");
        }
    }

    public class UpdateWorkoutPlanRequestValidator : AbstractValidator<UpdateWorkoutPlanRequest>
    {
        public UpdateWorkoutPlanRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Workout plan name is required.")
                .MaximumLength(100).WithMessage("Workout plan name should have at most 100 characters.");
            RuleFor(x => x.Description)
                 .MaximumLength(1000).WithMessage("Workout plan name should have at most 1000 characters. ");
            RuleFor(x => x.Category)
                .IsInEnum().WithMessage("Workout plan category is not a valid category.");
            RuleFor(x => x.DifficultyLevel)
                .InclusiveBetween(1, 5).WithMessage("Workout plan difficulty should be between 1 and 5.");
        }
    }

    public class AddWorkoutDayRequestValidator : AbstractValidator<AddWorkoutDayRequest>
    {
        public AddWorkoutDayRequestValidator()
        {
            RuleFor(x => x.Name)
               .NotEmpty().WithMessage("Workout plan name is required.")
               .MaximumLength(100).WithMessage("Workout plan name should have at most 100 characters.");
            RuleFor(x => x.DayOfWeek)
                .InclusiveBetween(1, 7).WithMessage("Workout day should be a number between 1 and 7.");
        }
    }

    public class UpdateWorkoutDayRequestValidator : AbstractValidator<UpdateWorkoutDayRequest>
    {
        public UpdateWorkoutDayRequestValidator()
        {
            RuleFor(x => x.Name)
               .NotEmpty().WithMessage("Workout plan name is required.")
               .MaximumLength(100).WithMessage("Workout plan name should have at most 100 characters.");
            RuleFor(x => x.DayOfWeek)
                .InclusiveBetween(1, 7).WithMessage("Workout day should be a number between 1 and 7.");
        }
    }

    public class AddExerciseToDayRequestValidator : AbstractValidator<AddExerciseToDayRequest>
    {
        public AddExerciseToDayRequestValidator()
        {
            RuleFor(x => x.ExerciseId)
                .GreaterThan(0).WithMessage("Exercise id should be grater than 0.");
            RuleFor(x => x.Sets)
                .InclusiveBetween(1, 100).WithMessage("Sets should be a number between 1 and 100.");
            RuleFor(x => x.Reps)
                .InclusiveBetween(1, 100).WithMessage("Reps should be a number between 1 and 100.");
            RuleFor(x => x.SetOrder)
                .GreaterThan(0).WithMessage("Set order should be a number greater than 0.");
        }
    }

    public class UpdateExerciseInDayRequestValidator : AbstractValidator<UpdateExerciseInDayRequest>
    {
        public UpdateExerciseInDayRequestValidator()
        {
            RuleFor(x => x.Sets)
               .InclusiveBetween(1, 100).WithMessage("Sets should be a number between 1 and 100.");
            RuleFor(x => x.Reps)
                .InclusiveBetween(1, 100).WithMessage("Reps should be a number between 1 and 100.");
            RuleFor(x => x.SetOrder)
                .GreaterThan(0).WithMessage("Set order should be a number greater than 0.");
        }
    }
}
