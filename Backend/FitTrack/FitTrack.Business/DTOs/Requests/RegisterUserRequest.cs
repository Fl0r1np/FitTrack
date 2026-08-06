using FitTrack.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using FitTrack.Domain.Enums;

namespace FitTrack.Business.DTOs.Requests
{
    public class RegisterUserRequest
    {

        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public DateTime BirthDay { get; set; }

        public Gender Gender { get; set; }

        public float WeightKg { get; set; }

        public float HeightCm { get; set; }

        public FitnessLevel FitnessLevel { get; set; }

    }
}
