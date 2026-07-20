using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Models
{
    public class WorkoutSessionExercisesEM
    {

        public int Id { get; set; }

        public int WorkoutSessionId { get; set; }

        public int ExerciseId { get; set; }

        public int Sets { get; set; }

        public int SetOrder { get; set; }
        
        public int Reps { get; set; }

        public float WeightKg { get; set; }

        public int DurationSeconds { get; set; }

        public int RestSeconds { get; set; }

        public int? Rpe { get; set; } // Rate of Perceived Exertion

        public bool IsCompleted { get; set; }

        public DateTime? CompletedAt { get; set; }

        // Navigation properties

        public WorkoutSessionEM WorkoutSession { get; set; } // Many-to-one

        public ExerciseEM Exercise { get; set; } // Many-to-one



    }
}
