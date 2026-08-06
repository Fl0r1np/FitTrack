using FitTrack.Domain.Enums;
using System;

namespace FitTrack.Business.DTOs.Requests
{
    public class CreateUserGoalRequest
    {
        public UserGoalType GoalType { get; set; }
        public float TargetWeightKg { get; set; }
        public DateTime TargetDate { get; set; }
    }
}
