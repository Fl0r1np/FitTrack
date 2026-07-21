using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Models
{
    public class WorkoutDayExercises
    {

        public int Id { get; set; }

        public int WorkoutDayId { get; set; }

        public int ExerciseId { get; set; }

        public int Sets { get; set; }

        public int SetOrder { get; set; }

        public int Resp { get; set; }

        // Navigation properties

        public WorkoutDay WorkoutDay { get; set; } // Many-to-one
        public Exercise Exercise { get; set; } // Many-to-one

    }
}
