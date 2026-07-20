using FitTrack.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Models
{
    public class WorkoutSession
    {

        public int Id { get; set; }

        public string UserId { get; set; }

        public DateTime Day { get; set; }

        public int? RefferenceWorkoutPlanId { get; set; }

        public DateTime StartedAt { get; set; }

        public DateTime? EndedAt { get; set; }

        public float? CaloriesBurned { get; set; }

        public WorkoutSessionFeeling OverallFeeling { get; set; }

        // Navigation properties

        public User User { get; set; } // Many-to-one

        public WorkoutPlan RefferenceWorkoutPlan { get; set; } // Many-to-one

        public ICollection<WorkoutSessionExercises> WorkoutSessionExercises { get; set; } // Junction



    }
}
