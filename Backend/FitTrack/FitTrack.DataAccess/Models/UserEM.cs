using FitTrack.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FitTrack.Domain.Enums;

namespace FitTrack.DataAccess.Models
{
    public class UserEM : IdentityUser<Guid>
    {

        public string FullName { get; set; }

        public DateTime BirthDay { get; set; }

        public Gender Gender { get; set; }

        public float WeightKg { get; set; }

        public string ProfilePictureFilename { get; set; }

        public float HeightCm { get; set; }

        public FitnessLevel FitnessLevel { get; set; }

        // Navigation properties
        public ICollection<ExerciseEM> CreatedExercises { get; set; } // One-to-many

        public ICollection<WorkoutPlanEM> CreatedWorkoutPlans { get; set; } // One-to-many

        public ICollection<UserGoalEM> UserGoals { get; set; } // One-to-many

        public ICollection<UserBodyWeightEM> BodyWeights { get; set; } // One-to-many

        public ICollection<WorkoutSessionEM> WorkoutSessions { get; set; } // One-to-many

        public ICollection<UserWorkoutPlansEM> WorkoutPlans { get; set; } // Junction

        public ICollection<UserCalorieLogEM> CalorieLogs { get; set; } // One-to-many

    }
}
