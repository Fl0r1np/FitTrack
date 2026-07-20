using FitTrack.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Models
{
    public class WorkoutPlan
    {

        public int Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string AuthorId { get; set; }

        public WorkoutCategory Category { get; set; }

        public int DifficultyLevel { get; set; }

        public bool IsPublic { get; set; }

        public DateTime CreatedAt { get; set; }

        public bool IsDeleted { get; set; }

        // Navigation properties
        public User Author { get; set; } // Many-to-one 

        public ICollection<WorkoutDay> WorkoutDays { get; set; } // One-to-many

        public ICollection<WorkoutSession> WorkoutSessions { get; set; } // One-to-many

        public ICollection<UserWorkoutPlans> UserWorkoutPlans { get; set; } // Junction

    }
}
