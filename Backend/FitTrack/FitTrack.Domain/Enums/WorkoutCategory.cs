using System;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Domain.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum WorkoutCategory
    {
        Strength,
        Cardio,
        Flexibility,
        Balance,
        Endurance,
        HIIT,
        CrossFit,
        Yoga,
        Pilates,
        Dance,
        MartialArts,
        FunctionalTraining
    }
}
