using FitTrack.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Business.DTOs.Requests
{
    public class UpdateUserRequest
    {
        public string FullName { get; set; } = string.Empty;

        public DateTime BirthDay { get; set; }

        public Gender Gender { get; set; }

        public float WeightKg { get; set; }

        public int FitnessLevel { get; set; }
    }
}
