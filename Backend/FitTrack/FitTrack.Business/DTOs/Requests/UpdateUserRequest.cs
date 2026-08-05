using FitTrack.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FitTrack.Domain.Enums;

namespace FitTrack.Business.DTOs.Requests
{
    public class UpdateUserRequest
    {
        public string FullName { get; set; } = string.Empty;

        public DateTime BirthDay { get; set; }

        public Gender Gender { get; set; }

        public float HeightCm { get; set; }

        public FitnessLevel FitnessLevel { get; set; }
    }
}
