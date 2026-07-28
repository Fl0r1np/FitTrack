using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Models
{
    public class WorkoutDayEM
    {
        public int Id { get; set; }

        public int WorkoutPlanId { get; set; }

        public string Name { get; set; }

        public int DayOfWeek { get; set; }


        // Navigation properties

        public WorkoutPlanEM WorkoutPlan { get; set; } // Many-to-one

        public ICollection<WorkoutDayExercisesEM> WorkoutExercises { get; set; } // Junction



    }
}
