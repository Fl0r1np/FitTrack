using FitTrack.Domain.Enums;

namespace FitTrack.Business.DTOs.Requests
{
    public class UpdateExerciseInDayRequest
    {
        public int Sets { get; set; }
        public int SetOrder { get; set; }
        public int Reps { get; set; }
    }
}
