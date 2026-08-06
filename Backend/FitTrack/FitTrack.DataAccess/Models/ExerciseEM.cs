using FitTrack.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Models
{
    public class ExerciseEM
    {

        public int Id { get; set; }

        public Guid AuthorId { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public MuscleGroup TargetMuscleGroup { get; set; }

        public int DifficultyLevel { get; set; }

        public string ImageUrl { get; set; }

        public string VideoUrl { get; set; }

        public bool IsPublic { get; set; }

        // Navigation property to the User entity
        public UserEM Author { get; set; } // Many-to-one

        public ICollection<WorkoutDayExercisesEM> WorkoutDays { get; set; } // Junction

        public ICollection<WorkoutSessionExercisesEM> WorkoutSessionExercises { get; set; } // Junction

    }
}
