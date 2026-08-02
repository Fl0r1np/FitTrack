using FitTrack.Business.DTOs.Responses;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FitTrack.Services.Interfaces
{
    public interface IExerciseService
    {
        /// <summary>
        /// Gets a list of all public exercises available in the system.
        /// </summary>
        /// <returns>
        /// Returns a <see cref="Task{IEnumerable{ExerciseResponse}}"> representing a collection of <see cref="ExerciseResponse"/> objects for public exercises.
        /// </returns>
        Task<IEnumerable<ExerciseResponse>> GetPublicExercisesAsync();
    }
}
