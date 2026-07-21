using FitTrack.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Models
{
    public class User : IdentityUser<Guid>
    {

        public string FullName { get; set; }

        public DateTime BirthDay { get; set; }

        public Gender Gender { get; set; }

        public float WeightKg { get; set; }

        public string ProfilePictureUrl { get; set; }

        public int FitnessLevel { get; set; }

        // Navigation properties
        public ICollection<Exercise> CreatedExercises { get; set; } // One-to-many

        public ICollection<WorkoutPlan> CreatedWorkoutPlans { get; set; } // One-to-many

        public ICollection<UserGoal> UserGoals { get; set; } // One-to-many

        public ICollection<UserBodyWeight> BodyWeights { get; set; } // One-to-many

        public ICollection<WorkoutSession> WorkoutSessions { get; set; } // One-to-many

        public ICollection<UserWorkoutPlans> WorkoutPlans { get; set; } // Junction

    }
}
