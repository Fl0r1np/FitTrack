using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Models
{
    public class UserWorkoutPlansEM
    {

        public Guid UserId { get; set; }
        public int WorkoutPlanId { get; set; }

        public bool IsSelected { get; set; }

        public bool IsDeleted { get; set; }

        // Navigation properties
        public UserEM User { get; set; } // Many-to-one
        public WorkoutPlanEM WorkoutPlan { get; set; } // Many-to-one

    }
}
