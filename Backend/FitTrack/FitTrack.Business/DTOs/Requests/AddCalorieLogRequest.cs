using System;

namespace FitTrack.Business.DTOs.Requests
{
    public class AddCalorieLogRequest
    {
        public float CaloriesKcal { get; set; }
        public string Notes { get; set; } = string.Empty;
    }
}
