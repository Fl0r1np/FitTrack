using FitTrack.Domain.Enums;
using System;
using System.Collections.Generic;

namespace FitTrack.Business.DTOs.Responses
{
    public class UserGoalStatsResponse
    {
        public int TotalGoals { get; set; }
        public int AchievedBeforeTarget { get; set; }
        public int AchievedAfterTarget { get; set; }
        public int InProgress { get; set; }
        public float OnTimeCompletionRate { get; set; } // Percentage
        public Dictionary<string, int> GoalTypeBreakdown { get; set; } = new Dictionary<string, int>();
        public float EstimatedCompletionProgress { get; set; } // Percentage
    }
}
