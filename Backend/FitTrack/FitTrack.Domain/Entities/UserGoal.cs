using System;
using FitTrack.Domain.Enums;

namespace FitTrack.Domain.Entities
{
    public class UserGoal
    {
        public int Id { get; set; }
        public Guid UserId { get; set; }
        public UserGoalType GoalType { get; set; }
        public float TargetWeightKg { get; set; }
        public DateTime TargetDate { get; set; }
        public DateTime SetAt { get; set; }
        public UserGoalStatus Status { get; set; }
        public DateTime? AchievedAt { get; set; }
        public string Notes { get; set; } = string.Empty;
    }
}
