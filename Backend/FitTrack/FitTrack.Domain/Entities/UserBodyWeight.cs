using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Domain.Entities
{
    public class UserBodyWeight
    {
        public int Id { get; set; }
        public Guid UserId { get; set; }
        public float WeightKg { get; set; }
        public DateTime RecordedAt { get; set; }
        public string Notes { get; set; } = string.Empty;
    }
}
