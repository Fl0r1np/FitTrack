using System;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Domain.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum FitnessLevel
    {
        Beginner = 1,
        Novice = 2,
        Intermediate = 3,
        Advanced = 4,
        Expert = 5
    }
}
