using System;
using System.Collections.Generic;

namespace FitTrack.Domain.Entities
{
    public class WorkoutDay
    {
        public int Id { get; set; }
        public int WorkoutPlanId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int DayOfWeek { get; set; }

        public WorkoutPlan WorkoutPlan { get; set; }
        public ICollection<WorkoutDayExercise> WorkoutExercises { get; set; } = new List<WorkoutDayExercise>();
    }
}
