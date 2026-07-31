using System;
using System.Text.Json.Serialization;

namespace FitTrack.Domain.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum UserGoalStatus
    {
        Active,
        Achieved,
        Abandoned
    }
}
