using FitTrack.Domain.Enums;

namespace FitTrack.Business.DTOs.Requests
{
    public class CreateWorkoutPlanRequest
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public WorkoutCategory Category { get; set; }
        public int DifficultyLevel { get; set; }
        public bool IsPublic { get; set; }
    }

    public class UpdateWorkoutPlanRequest : CreateWorkoutPlanRequest
    {
    }

    public class AddWorkoutDayRequest
    {
        public string Name { get; set; }
        public int DayOfWeek { get; set; }
    }

    public class UpdateWorkoutDayRequest : AddWorkoutDayRequest
    {
    }

    public class AddExerciseToDayRequest
    {
        public int ExerciseId { get; set; }
        public int Sets { get; set; }
        public int SetOrder { get; set; }
        public int Reps { get; set; }
    }

    public class UpdateExerciseInDayRequest
    {
        public int Sets { get; set; }
        public int SetOrder { get; set; }
        public int Reps { get; set; }
    }
}
