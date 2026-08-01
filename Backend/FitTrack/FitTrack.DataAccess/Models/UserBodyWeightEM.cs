using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Models
{
    public class UserBodyWeightEM
    {

        public int Id { get; set; }
        public Guid UserId { get; set; }
        public float WeightKg { get; set; }
        public DateTime RecordedAt { get; set; }

        public string? Notes { get; set; }

        // Navigation property to the User entity
        public UserEM User { get; set; } // Many-to-one

    }
}
