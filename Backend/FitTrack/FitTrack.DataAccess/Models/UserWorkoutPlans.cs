using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Models
{
    public class UserWorkoutPlans
    {

        public string UserId { get; set; }
        public int WorkoutPlanId { get; set; }

        public bool IsSelected { get; set; }

        public bool IsDeleted { get; set; }

        // Navigation properties
        public User User { get; set; } // Many-to-one
        public WorkoutPlan WorkoutPlan { get; set; } // Many-to-one

    }
}
