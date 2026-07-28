using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Models
{
    public class WorkoutDayExercisesEM
    {

        public int Id { get; set; }

        public int WorkoutDayId { get; set; }

        public int ExerciseId { get; set; }

        public int Sets { get; set; }

        public int SetOrder { get; set; }

        public int Resp { get; set; }

        // Navigation properties

        public WorkoutDayEM WorkoutDay { get; set; } // Many-to-one
        public ExerciseEM Exercise { get; set; } // Many-to-one

    }
}
