using System;

namespace FitTrack.Domain.Entities
{
    public class UserWorkoutPlan
    {
        public Guid UserId { get; set; }
        public int WorkoutPlanId { get; set; }
        public bool IsSelected { get; set; }
        public bool IsDeleted { get; set; }

        public User User { get; set; }
        public WorkoutPlan WorkoutPlan { get; set; }
    }
}
