using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Models
{
    public class WorkoutDay
    {
        public int Id { get; set; }

        public int WorkoutPlanId { get; set; }

        public string Name { get; set; }

        public int DayOfWeek { get; set; }


        // Navigation properties

        public WorkoutPlan WorkoutPlan { get; set; } // Many-to-one

        public ICollection<WorkoutDayExercises> WorkoutExercises { get; set; } // Junction



    }
}
