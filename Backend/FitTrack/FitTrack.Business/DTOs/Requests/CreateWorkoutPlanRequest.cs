using FitTrack.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Business.DTOs.Requests
{
    public class CreateWorkoutPlanRequest
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public WorkoutCategory Category { get; set; }
        public int DifficultyLevel { get; set; }
        public bool IsPublic { get; set; }
    }
}
