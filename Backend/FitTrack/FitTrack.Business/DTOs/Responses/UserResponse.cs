using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Business.DTOs.Responses
{
    public class UserResponse
    {
        public string Id { get; set; }
        public string Email { get; set; } = string.Empty;
        
        public string Password { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;
        public DateTime BirthDay { get; set; }

        public string Gender { get; set; } = string.Empty;

        public float WeightKg { get; set; }

        public int FitnessLevel { get; set; }
    }
}
