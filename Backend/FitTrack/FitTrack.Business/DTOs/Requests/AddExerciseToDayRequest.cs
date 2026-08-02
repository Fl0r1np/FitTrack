using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Business.DTOs.Requests
{
    public class AddExerciseToDayRequest
    {
        public int ExerciseId { get; set; }
        public int Sets { get; set; }
        public int SetOrder { get; set; }
        public int Reps { get; set; }
    }
}
