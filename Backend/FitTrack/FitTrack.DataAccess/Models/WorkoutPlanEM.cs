using FitTrack.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Models
{
    public class WorkoutPlanEM
    {

        public int Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public Guid AuthorId { get; set; }

        public WorkoutCategory Category { get; set; }

        public int DifficultyLevel { get; set; }

        public bool IsPublic { get; set; }

        public DateTime CreatedAt { get; set; }

        public bool IsDeleted { get; set; }

        // Navigation properties
        public UserEM Author { get; set; } // Many-to-one 

        public ICollection<WorkoutDayEM> WorkoutDays { get; set; } // One-to-many

        public ICollection<WorkoutSessionEM> WorkoutSessions { get; set; } // One-to-many

        public ICollection<UserWorkoutPlansEM> UserWorkoutPlans { get; set; } // Junction

    }
}
