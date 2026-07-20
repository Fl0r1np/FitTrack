using FitTrack.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Domain.Entities
{
    public class User
    {

        public string Id { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public DateTime BirthDay { get; set; } = DateTime.MinValue;

        public Gender Gender { get; set; } = Gender.Other;

        public float WeightKg { get; set; } = 0;

        public string ProfilePictureUrl { get; set; } = string.Empty;

        public int FitnessLevel { get; set; } = 0;

    }
}
