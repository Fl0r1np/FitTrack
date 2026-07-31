using FitTrack.Domain.Enums;
using System;

namespace FitTrack.Business.DTOs.Requests
{
    public class UpdateUserGoalStatusRequest
    {
        public UserGoalStatus Status { get; set; }
        public string Notes { get; set; } = string.Empty;
    }
}
