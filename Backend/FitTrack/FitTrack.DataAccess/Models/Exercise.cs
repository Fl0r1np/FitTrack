using FitTrack.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Models
{
    public class Exercise
    {

        public int Id { get; set; }

        public string AuthorId { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public MuscleGroup TargetMuscleGroup { get; set; }

        public int DifficultyLevel { get; set; }

        public string ImageUrl { get; set; }

        public string VideoUrl { get; set; }

        public bool IsPublic { get; set; }

        // Navigation property to the User entity
        public User Author { get; set; } // Many-to-one

        public ICollection<WorkoutDayExercises> WorkoutDays { get; set; } // Junction

        public ICollection<WorkoutSessionExercises> WorkoutSessionExercises { get; set; } // Junction

    }
}
