using System;
using System.ComponentModel.DataAnnotations;

namespace FitTrack.Business.DTOs.Requests
{
    public class SetCurrentPlanRequest
    {
        [Required]
        public int WorkoutPlanId { get; set; }
    }
}
