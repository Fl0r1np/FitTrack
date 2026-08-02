using FitTrack.Domain.Enums;
using System;
using System.Collections.Generic;

namespace FitTrack.Business.DTOs.Responses
{
    public class WorkoutPlanResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Guid AuthorId { get; set; }
        public WorkoutCategory Category { get; set; }
        public int DifficultyLevel { get; set; }
        public bool IsPublic { get; set; }
    }

    public class WorkoutPlanDetailResponse : WorkoutPlanResponse
    {
        public List<WorkoutDayResponse> WorkoutDays { get; set; } = new List<WorkoutDayResponse>();
    }

    public class WorkoutDayResponse
    {
        public int Id { get; set; }
        public int WorkoutPlanId { get; set; }
        public string Name { get; set; }
        public int DayOfWeek { get; set; }
        public List<WorkoutDayExerciseResponse> Exercises { get; set; } = new List<WorkoutDayExerciseResponse>();
    }

    public class WorkoutDayExerciseResponse
    {
        public int Id { get; set; }
        public int WorkoutDayId { get; set; }
        public int ExerciseId { get; set; }
        public int Sets { get; set; }
        public int SetOrder { get; set; }
        public int Reps { get; set; }
        public ExerciseResponse Exercise { get; set; }
    }

    public class ExerciseResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public MuscleGroup TargetMuscleGroup { get; set; }
        public int DifficultyLevel { get; set; }
        public string ImageUrl { get; set; }
        public string VideoUrl { get; set; }
    }
}
