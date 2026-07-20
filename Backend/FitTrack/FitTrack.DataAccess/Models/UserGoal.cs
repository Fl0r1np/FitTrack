using FitTrack.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Models
{
    public class UserGoal
    {

        public int Id { get; set; }

        public string UserId { get; set; }

        public UserGoalType GoalType { get; set; }

        public float TargetWeightKg { get; set; }

        public DateTime SetAt { get; set; }

        public DateTime TargetDate { get; set; }
        
        public DateTime? AchivedAt { get; set; }

        public string Notes { get; set; }



        // Navigation property to the User entity
        public User User { get; set; } // Many-to-one

    }
}
