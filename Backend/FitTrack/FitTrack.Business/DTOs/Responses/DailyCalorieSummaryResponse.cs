using System;

namespace FitTrack.Business.DTOs.Responses
{
    public class DailyCalorieSummaryResponse
    {
        public DateOnly Date { get; set; }
        public float TotalCaloriesConsumed { get; set; }
        public float DailyTarget { get; set; }
        public bool HasEntries { get; set; }
        public string FeedbackMessage { get; set; }
        public float PercentageOfTarget { get; set; }
    }
}
