using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FitTrack.Domain.Enums;

namespace FitTrack.Business.DTOs.Responses
{
    public class UserResponse
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public DateTime BirthDay { get; set; }
        public string Gender { get; set; } = string.Empty;
        public float WeightKg { get; set; }
        public float HeightCm { get; set; }
        public FitnessLevel FitnessLevel { get; set; }
        public string ProfilePictureUrl { get; set; } = string.Empty;
        public bool EmailConfirmed { get; set; }
    }
}
