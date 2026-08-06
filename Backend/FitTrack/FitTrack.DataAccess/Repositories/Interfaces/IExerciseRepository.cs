using FitTrack.Domain.Entities;
using FitTrack.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Repositories.Interfaces
{
    public interface IExerciseRepository
    {
        /// <summary>
        /// Gets an exercise by its ID.
        /// </summary>
        /// <param name="id">
        /// An integer representing the ID of the exercise to retrieve.
        /// </param>
        /// <returns>
        /// Returns a <see cref="Task{Exercise}"> that contains the Exercise object with the specified ID, or null if no exercise with that ID exists.
        /// </returns>
        Task<Exercise> GetExerciseByIdAsync(int id);

        /// <summary>
        /// Gets a list of exercises that are available for the user to view and use. This includes exercises that are public and those that are private but belong to the user.
        /// </summary>
        /// <returns>
        /// Returns a <see cref="Task{List{Exercise}}"> that contains a list of Exercise objects that are available for the user to view and use.
        /// </returns>
        Task<List<Exercise>> GetAvailableExercisesAsync();
    }
}
