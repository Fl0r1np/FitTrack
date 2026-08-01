using System;

namespace FitTrack.Business.DTOs.Responses
{
    public class BodyWeightResponse
    {
        public float WeightKg { get; set; }
        public DateTime RecordedAt { get; set; }
        public string Notes { get; set; } = "None";
    }
}
