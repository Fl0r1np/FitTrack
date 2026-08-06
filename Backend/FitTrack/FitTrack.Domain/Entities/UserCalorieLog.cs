using System;

namespace FitTrack.Domain.Entities
{
    public class UserCalorieLog
    {
        public int Id { get; set; }
        public Guid UserId { get; set; }
        public float CaloriesKcal { get; set; }
        public DateTime LoggedAt { get; set; }
        public string Notes { get; set; } = string.Empty;
    }
}
