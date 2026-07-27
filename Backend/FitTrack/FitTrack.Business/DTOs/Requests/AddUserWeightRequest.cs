using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Business.DTOs.Requests
{
    public class AddUserWeightRequest
    {
        public float WeightKg { get; set; }
        public DateTime RecordedAt { get; set; }
        public string Notes { get; set; } = "None";
    }
}
