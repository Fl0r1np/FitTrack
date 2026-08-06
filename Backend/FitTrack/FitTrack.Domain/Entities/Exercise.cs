using FitTrack.Domain.Enums;
using System;

namespace FitTrack.Domain.Entities
{
    public class Exercise
    {
        public int Id { get; set; }
        public Guid AuthorId { get; set; } = Guid.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public MuscleGroup TargetMuscleGroup { get; set; }
        public int DifficultyLevel { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string VideoUrl { get; set; } = string.Empty;
        public bool IsPublic { get; set; }

        public User Author { get; set; }
    }
}
