using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Models
{
    public class UserBodyWeight
    {

        public int Id { get; set; }
        public string UserId { get; set; }
        public float WeightKg { get; set; }
        public DateTime RecordedAt { get; set; }

        public string Notes { get; set; }

        // Navigation property to the User entity
        public User User { get; set; } // Many-to-one

    }
}
