using FitTrack.Domain.Entities;
using FitTrack.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Repositories.Interfaces
{
    public interface IWorkoutPlanRepository
    {
        /// <summary>
        /// Creates a new workout plan in the database.
        /// </summary>
        /// <param name="plan">
        /// A <see cref="WorkoutPlan"/> object containing the details of the workout plan to be created.
        /// </param>
        /// <returns>
        /// Returns the created <see cref="WorkoutPlan"/> object with its assigned ID and other properties.
        /// </returns>
        Task<WorkoutPlan> CreateWorkoutPlanAsync(WorkoutPlan plan);

        /// <summary>
        /// Gets a workout plan by its ID.
        /// </summary>
        /// <param name="id">
        /// An integer representing the ID of the workout plan to retrieve.
        /// </param>
        /// <returns>
        /// Returns a <see cref="WorkoutPlan"/> object if found; otherwise, returns null.
        /// </returns>
        Task<WorkoutPlan> GetWorkoutPlanByIdAsync(int id);

        /// <summary>
        /// Searches for public workout plans based on the provided criteria.
        /// </summary>
        /// <param name="searchTerm">
        /// A string representing the search term to filter workout plans by name or description.
        /// </param>
        /// <param name="category">
        /// A nullable <see cref="WorkoutCategory"/> enum value to filter workout plans by category. If null, no category filtering is applied.
        /// </param>
        /// <param name="authorId">
        /// A nullable <see cref="Guid"/> representing the ID of the author to filter workout plans by author. If null, no author filtering is applied.
        /// </param>
        /// <param name="dayOfWeek">
        /// A nullable integer representing the day of the week (0 for Sunday, 1 for Monday, ..., 6 for Saturday) to filter workout plans that have workouts scheduled on that day. If null, no day filtering is applied.
        /// </param>
        /// <param name="sortByDifficultyDesc">
        /// A boolean indicating whether to sort the results by difficulty level in descending order. If false, results are sorted in ascending order.
        /// </param>
        /// <param name="skip">
        /// An integer representing the number of records to skip for pagination purposes.
        /// </param>
        /// <param name="take">
        /// An integer representing the number of records to take for pagination purposes.
        /// </param>
        /// <returns>
        /// Returns a list of <see cref="WorkoutPlan"/> objects that match the search criteria. If no plans are found, an empty list is returned.
        /// </returns>
        Task<List<WorkoutPlan>> SearchPublicWorkoutPlansAsync(
            string? searchTerm, 
            WorkoutCategory? category, 
            Guid? authorId, 
            int? dayOfWeek, 
            bool sortByDifficultyDesc,
            int skip, 
            int take,
            Guid? excludeAuthorId = null);

        /// <summary>
        /// Gets the favorite workout plans of a specific user.
        /// </summary>
        /// <param name="userId">
        /// A <see cref="Guid"/> representing the ID of the user whose favorite workout plans are to be retrieved.
        /// </param>
        /// <returns>
        /// Returns a list of <see cref="WorkoutPlan"/> objects that are marked as favorites by the specified user. If the user has no favorite plans, an empty list is returned.
        /// </returns>
        Task<List<WorkoutPlan>> GetUserFavoritePlansAsync(Guid userId);

        /// <summary>
        /// Gets the workout plans authored by a specific user.
        /// </summary>
        /// <param name="userId">
        /// A <see cref="Guid"/> representing the ID of the user whose authored workout plans are to be retrieved.
        /// </param>
        /// <returns>
        /// Returns a list of <see cref="WorkoutPlan"/> objects that are authored by the specified user. If the user has not authored any plans, an empty list is returned.
        /// </returns>
        Task<List<WorkoutPlan>> GetUserAuthoredPlansAsync(Guid userId);

        /// <summary>
        /// Gets the current workout plan of a specific user.
        /// </summary>
        /// <param name="userId">
        /// A <see cref="Guid"/> representing the ID of the user whose current workout plan is to be retrieved.
        /// </param>
        /// <returns>
        /// Returns the <see cref="WorkoutPlan"/> object that is currently set as the user's active plan. If the user has no current plan, null is returned.
        /// </returns>
        Task<WorkoutPlan> GetUserCurrentPlanAsync(Guid userId);

        /// <summary>
        /// Updates an existing workout plan in the database.
        /// </summary>
        /// <param name="plan">
        /// A <see cref="WorkoutPlan"/> object containing the updated details of the workout plan. The plan must have a valid ID corresponding to an existing workout plan in the database.
        /// </param>
        /// <returns>
        /// Returns the updated <see cref="WorkoutPlan"/> object after the changes have been saved to the database. If the plan does not exist, an exception will be thrown.
        /// </returns>
        Task<WorkoutPlan> UpdateWorkoutPlanAsync(WorkoutPlan plan);

        /// <summary>
        /// Deletes a workout plan from the database by its ID.
        /// </summary>
        /// <param name="id">
        /// A integer representing the ID of the workout plan to be deleted. The plan must exist in the database; otherwise, an exception will be thrown.
        /// </param>
        /// <returns>
        /// Completes the task of deleting the workout plan. If the deletion is successful, the task completes without returning a value. If the plan does not exist, an exception will be thrown.
        /// </returns>
        Task DeleteWorkoutPlanAsync(int id);

        /// <summary>
        /// Adds a new workout day to an existing workout plan in the database.
        /// </summary>
        /// <param name="day">
        /// A <see cref="WorkoutDay"/> object containing the details of the workout day to be added. The day must have a valid WorkoutPlanId corresponding to an existing workout plan in the database.
        /// </param>
        /// <returns>
        /// Completes the task of adding the workout day. If the addition is successful, the task completes without returning a value. If the associated workout plan does not exist, an exception will be thrown.
        /// </returns>
        Task AddWorkoutDayAsync(WorkoutDay day);

        /// <summary>
        /// Updates an existing workout day in the database.
        /// </summary>
        /// <param name="day">
        /// A <see cref="WorkoutDay"/> object containing the updated details of the workout day. The day must have a valid ID corresponding to an existing workout day in the database.
        /// </param>
        /// <returns>
        /// Completes the task of updating the workout day. If the update is successful, the task completes without returning a value. If the workout day does not exist, an exception will be thrown.
        /// </returns>
        Task UpdateWorkoutDayAsync(WorkoutDay day);

        /// <summary>
        /// Deletes a workout day from the database by its ID.
        /// </summary>
        /// <param name="dayId">
        /// A integer representing the ID of the workout day to be deleted. The day must exist in the database; otherwise, an exception will be thrown.
        /// </param>
        /// <returns>
        /// Completes the task of deleting the workout day. If the deletion is successful, the task completes without returning a value. If the workout day does not exist, an exception will be thrown.
        /// </returns>
        Task DeleteWorkoutDayAsync(int dayId);

        /// <summary>
        /// Adds a new exercise to a specific workout day in the database.
        /// </summary>
        /// <param name="exercise">
        /// A <see cref="WorkoutDayExercise"/> object containing the details of the exercise to be added to the workout day. The exercise must have a valid WorkoutDayId corresponding to an existing workout day in the database.
        /// </param>
        /// <returns>
        /// Completes the task of adding the exercise to the workout day. If the addition is successful, the task completes without returning a value. If the associated workout day does not exist, an exception will be thrown.
        /// </returns>
        Task AddExerciseToDayAsync(WorkoutDayExercise exercise);

        /// <summary>
        /// Updates an existing exercise in a specific workout day in the database.
        /// </summary>
        /// <param name="exercise">
        /// A <see cref="WorkoutDayExercise"/> object containing the updated details of the exercise. The exercise must have a valid ID corresponding to an existing exercise in the workout day in the database.
        /// </param>
        /// <returns>
        /// Completes the task of updating the exercise in the workout day. If the update is successful, the task completes without returning a value. If the exercise does not exist, an exception will be thrown.
        /// </returns>
        Task UpdateExerciseInDayAsync(WorkoutDayExercise exercise);

        /// <summary>
        /// Deletes an exercise from a specific workout day in the database by its ID.
        /// </summary>
        /// <param name="workoutDayExerciseId">
        /// A integer representing the ID of the exercise to be deleted from the workout day. The exercise must exist in the database; otherwise, an exception will be thrown.
        /// </param>
        /// <returns>
        /// Completes the task of deleting the exercise from the workout day. If the deletion is successful, the task completes without returning a value. If the exercise does not exist, an exception will be thrown.
        /// </returns>
        Task DeleteExerciseFromDayAsync(int workoutDayExerciseId);

        /// <summary>
        /// Adds a workout plan to a user's list of favorite plans.
        /// </summary>
        /// <param name="userId">
        /// A <see cref="Guid"/> representing the ID of the user who wants to add the workout plan to their favorites.
        /// </param>
        /// <param name="workoutPlanId">
        /// A integer representing the ID of the workout plan to be added to the user's favorites. The plan must exist in the database; otherwise, an exception will be thrown.
        /// </param>
        /// <returns>
        /// Completes the task of adding the workout plan to the user's favorites. If the addition is successful, the task completes without returning a value. If the workout plan does not exist, an exception will be thrown.
        /// </returns>
        Task AddPlanToFavoritesAsync(Guid userId, int workoutPlanId);

        /// <summary>
        /// Removes a workout plan from a user's list of favorite plans.
        /// </summary>
        /// <param name="userId">
        /// A <see cref="Guid"/> representing the ID of the user who wants to remove the workout plan from their favorites.
        /// </param>
        /// <param name="workoutPlanId">
        /// A integer representing the ID of the workout plan to be removed from the user's favorites. The plan must exist in the user's favorites; otherwise, an exception will be thrown.
        /// </param>
        /// <returns>
        /// Completes the task of removing the workout plan from the user's favorites. If the removal is successful, the task completes without returning a value. If the workout plan does not exist in the user's favorites, an exception will be thrown.
        /// </returns>
        Task RemovePlanFromFavoritesAsync(Guid userId, int workoutPlanId);

        /// <summary>
        /// Sets a specific workout plan as the current active plan for a user.
        /// </summary>
        /// <param name="userId">
        /// A <see cref="Guid"/> representing the ID of the user for whom the workout plan is to be set as current.
        /// </param>
        /// <param name="workoutPlanId">
        /// A integer representing the ID of the workout plan to be set as the user's current active plan. The plan must exist in the database; otherwise, an exception will be thrown.
        /// </param>
        /// <returns>
        /// Completes the task of setting the workout plan as the user's current active plan. If the operation is successful, the task completes without returning a value. If the workout plan does not exist, an exception will be thrown.
        /// </returns>
        Task SetUserCurrentPlanAsync(Guid userId, int workoutPlanId);

        /// <summary>
        /// Removes the current workout plan association for the specified user.
        /// </summary>
        /// <param name="userId">
        /// The unique identifier of the user.
        /// </param>
        /// <returns>
        /// A task representing the asynchronous operation.
        /// </returns>
        Task UnsetUserCurrentPlanAsync(Guid userId);
    }
}
