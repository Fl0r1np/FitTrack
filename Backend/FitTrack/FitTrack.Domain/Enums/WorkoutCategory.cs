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
        Hypertrophy = 0,
        Strength = 1,
        Endurance = 2,
        WeightLoss = 3,
        GeneralFitness = 4,
        Flexibility = 5
    }
}
