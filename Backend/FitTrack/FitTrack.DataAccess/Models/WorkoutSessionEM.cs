using FitTrack.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Models
{
    public class WorkoutSessionEM
    {

        public int Id { get; set; }

        public Guid UserId { get; set; }

        public DateTime Day { get; set; }

        public int? RefferenceWorkoutPlanId { get; set; }

        public DateTime StartedAt { get; set; }

        public DateTime? EndedAt { get; set; }

        public float? CaloriesBurned { get; set; }

        public WorkoutSessionFeeling OverallFeeling { get; set; }

        // Navigation properties

        public UserEM User { get; set; } // Many-to-one

        public WorkoutPlanEM RefferenceWorkoutPlan { get; set; } // Many-to-one

        public ICollection<WorkoutSessionExercisesEM> WorkoutSessionExercises { get; set; } // Junction



    }
}
