using FitTrack.Domain.Enums;
using System;
using System.Collections.Generic;

namespace FitTrack.Domain.Entities
{
    public class WorkoutPlan
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public Guid AuthorId { get; set; } = Guid.Empty;
        public WorkoutCategory Category { get; set; }
        public int DifficultyLevel { get; set; }
        public bool IsPublic { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsDeleted { get; set; }

        public User Author { get; set; }
        public ICollection<WorkoutDay> WorkoutDays { get; set; } = new List<WorkoutDay>();
    }
}
