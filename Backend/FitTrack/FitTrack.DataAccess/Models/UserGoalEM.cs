using FitTrack.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Models
{
    public class UserGoalEM
    {
        public int Id { get; set; }
        public Guid UserId { get; set; }
        public UserGoalType GoalType { get; set; }
        public float TargetWeightKg { get; set; }
        public DateTime SetAt { get; set; }
        public DateTime TargetDate { get; set; }
        public DateTime? AchievedAt { get; set; }
        public string? Notes { get; set; }
        public UserGoalStatus Status { get; set; }

        // Navigation property to the User entity
        public UserEM User { get; set; } // Many-to-one

    }
}
