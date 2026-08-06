using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitTrack.DataAccess.Models
{
    public class UserCalorieLogEM
    {
        public int Id { get; set; }
        public Guid UserId { get; set; }
        public float CaloriesKcal { get; set; }
        public DateTime LoggedAt { get; set; }
        public string Notes { get; set; } = string.Empty;

        // Navigation properties
        public UserEM User { get; set; }
    }
}
