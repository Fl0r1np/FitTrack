using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Business.DTOs.Requests
{
    public class AddWorkoutDayRequest
    {
        public string Name { get; set; }
        public int DayOfWeek { get; set; }
    }
}
