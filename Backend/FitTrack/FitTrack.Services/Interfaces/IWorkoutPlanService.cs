using FitTrack.Business.DTOs.Requests;
using FitTrack.Business.DTOs.Responses;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FitTrack.Services.Interfaces
{
    public interface IWorkoutPlanService
    {
        /// <summary>
        /// Creates a new workout plan for the specified author.
        /// </summary>
        /// <param name="authorId">
        /// A <see cref="Guid"> for the author of the workout plan.
        /// </param>
        /// <param name="request">
        /// A <see cref="Task{WorkoutPlanDetailResponse}"> containing the details of the workout plan to be created.
        /// </param>
        /// <returns>
        /// Returns a <see cref="Task{WorkoutPlanDetailResponse}"> representing the asynchronous operation, containing the details of the created workout plan.
        /// </returns>
        Task<WorkoutPlanDetailResponse> CreateWorkoutPlanAsync(Guid authorId, CreateWorkoutPlanRequest request);

        /// <summary>
        /// Gets a workout plan by its ID for the specified user.
        /// </summary>
        /// <param name="userId">
        /// A <see cref="Guid"> for the user requesting the workout plan.
        /// </param>
        /// <param name="id">
        /// A <see cref="int"> representing the ID of the workout plan to retrieve.
        /// </param>
        /// <returns>
        /// Returns a <see cref="Task{WorkoutPlanDetailResponse}"> representing the asynchronous operation, containing the details of the requested workout plan.
        /// </returns>
        Task<WorkoutPlanDetailResponse> GetWorkoutPlanByIdAsync(Guid userId, int id);

        /// <summary>
        /// Searches for public workout plans based on the provided criteria.
        /// </summary>
        /// <param name="userId">
        /// A <see cref="Guid"> for the user performing the search.
        /// </param>
        /// <param name="searchTerm">
        /// A <see cref="string"> representing the search term to filter workout plans by name or description. If null or empty, no filtering by search term is applied.
        /// </param>
        /// <param name="category">
        /// A <see cref="string"> representing the category to filter workout plans. If null or empty, no filtering by category is applied.
        /// </param>
        /// <param name="authorId">
        /// A <see cref="Guid?"> representing the author ID to filter workout plans. If null, no filtering by author is applied.
        /// </param>
        /// <param name="dayOfWeek">
        /// A <see cref="int?"> representing the day of the week to filter workout plans. If null, no filtering by day of the week is applied.
        /// </param>
        /// <param name="sortByDifficultyDesc">
        /// A <see cref="bool"> indicating whether to sort the results by difficulty in descending order. If false, results are sorted in ascending order.
        /// </param>
        /// <param name="skip">
        /// A <see cref="int"> representing the number of workout plans to skip for pagination.
        /// </param>
        /// <param name="take">
        /// A <see cref="int"> representing the number of workout plans to take for pagination.
        /// </param>
        /// <returns>
        /// Returns a <see cref="Task{List{WorkoutPlanResponse}}"> representing the asynchronous operation, containing a list of workout plans that match the search criteria.
        /// </returns>
        Task<List<WorkoutPlanResponse>> SearchPublicWorkoutPlansAsync(Guid userId, string? searchTerm, string? category, Guid? authorId, int? dayOfWeek, bool sortByDifficultyDesc, int skip, int take);

        /// <summary>
        /// Gets the list of workout plans that the specified user has marked as favorites.
        /// </summary>
        /// <param name="userId">
        /// A <see cref="Guid"> for the user whose favorite workout plans are to be retrieved.
        /// </param>
        /// <returns>
        /// Returns a <see cref="Task{List{WorkoutPlanResponse}}"> representing the asynchronous operation, containing a list of the user's favorite workout plans.
        /// </returns>
        Task<List<WorkoutPlanResponse>> GetUserFavoritePlansAsync(Guid userId);

        /// <summary>
        /// Gets the list of workout plans that the specified user has authored.
        /// </summary>
        /// <param name="userId">
        /// A <see cref="Guid"> for the user whose authored workout plans are to be retrieved.
        /// </param>
        /// <returns>
        /// Returns a <see cref="Task{List{WorkoutPlanResponse}}"> representing the asynchronous operation, containing a list of the user's authored workout plans.
        /// </returns>
        Task<List<WorkoutPlanResponse>> GetUserAuthoredPlansAsync(Guid userId);

        /// <summary>
        /// Gets the current workout plan of the specified user, if any.
        /// </summary>
        /// <param name="userId">
        /// A <see cref="Guid"> for the user whose current workout plan is to be retrieved.
        /// </param>
        /// <returns>
        /// Returns a <see cref="Task{WorkoutPlanDetailResponse}"> representing the asynchronous operation, containing the details of the user's current workout plan, or null if the user has no current plan.
        /// </returns>
        Task<WorkoutPlanDetailResponse> GetUserCurrentPlanAsync(Guid userId);

        /// <summary>
        /// Updates an existing workout plan for the specified user.
        /// </summary>
        /// <param name="userId">
        /// A <see cref="Guid"> for the user requesting the update of the workout plan.
        /// </param>
        /// <param name="id">
        /// A <see cref="int"> representing the ID of the workout plan to be updated.
        /// </param>
        /// <param name="request">
        /// A <see cref="UpdateWorkoutPlanRequest"> containing the updated details of the workout plan.
        /// </param>
        /// <returns>
        /// Returns a <see cref="Task{WorkoutPlanDetailResponse}"> representing the asynchronous operation, containing the details of the updated workout plan.
        /// </returns>
        Task<WorkoutPlanDetailResponse> UpdateWorkoutPlanAsync(Guid userId, int id, UpdateWorkoutPlanRequest request);

        /// <summary>
        /// Deletes an existing workout plan for the specified user.
        /// </summary>
        /// <param name="userId">
        /// A <see cref="Guid"> for the user requesting the deletion of the workout plan.
        /// </param>
        /// <param name="id">
        /// A <see cref="int"> representing the ID of the workout plan to be deleted.
        /// </param>
        /// <returns>
        /// Returns a <see cref="Task"> representing the asynchronous operation of deleting the workout plan.
        /// </returns>
        Task DeleteWorkoutPlanAsync(Guid userId, int id);

        /// <summary>
        /// Adds a new workout day to the specified workout plan for the user.
        /// </summary>
        /// <param name="userId">
        /// A <see cref="Guid"> for the user adding the workout day.
        /// </param>
        /// <param name="workoutPlanId">
        /// A <see cref="int"> representing the ID of the workout plan to which the day will be added.
        /// </param>
        /// <param name="request">
        /// A <see cref="AddWorkoutDayRequest"> containing the details of the workout day to be added.
        /// </param>
        /// <returns>
        /// Returns a <see cref="Task{WorkoutDayResponse}"> representing the asynchronous operation, containing the details of the added workout day.
        /// </returns>
        Task<WorkoutDayResponse> AddWorkoutDayAsync(Guid userId, int workoutPlanId, AddWorkoutDayRequest request);

        /// <summary>
        /// Updates an existing workout day in the specified workout plan for the user.
        /// </summary>
        /// <param name="userId">
        /// A <see cref="Guid"> for the user updating the workout day.
        /// </param>
        /// <param name="workoutPlanId">
        /// A <see cref="int"> representing the ID of the workout plan containing the day to be updated.
        /// </param>
        /// <param name="dayId">
        /// A <see cref="int"> representing the ID of the workout day to be updated.
        /// </param>
        /// <param name="request">
        /// A <see cref="UpdateWorkoutDayRequest"> containing the updated details of the workout day.
        /// </param>
        /// <returns>
        /// Returns a <see cref="Task{WorkoutDayResponse}"> representing the asynchronous operation, containing the details of the updated workout day.
        /// </returns>
        Task<WorkoutDayResponse> UpdateWorkoutDayAsync(Guid userId, int workoutPlanId, int dayId, UpdateWorkoutDayRequest request);

        /// <summary>
        /// Deletes an existing workout day from the specified workout plan for the user.
        /// </summary>
        /// <param name="userId">
        /// A <see cref="Guid"> for the user deleting the workout day.
        /// </param>
        /// <param name="workoutPlanId">
        /// A <see cref="int"> representing the ID of the workout plan from which the day will be deleted.
        /// </param>
        /// <param name="dayId">
        /// A <see cref="int"> representing the ID of the workout day to be deleted.
        /// </param>
        /// <returns>
        /// Completes a <see cref="Task"> representing the asynchronous operation of deleting the workout day.
        /// </returns>
        Task DeleteWorkoutDayAsync(Guid userId, int workoutPlanId, int dayId);

        /// <summary>
        /// Adds a new exercise to the specified workout day in the workout plan for the user.
        /// </summary>
        /// <param name="userId">
        /// A <see cref="Guid"> for the user adding the exercise to the workout day.
        /// </param>
        /// <param name="workoutPlanId">
        /// A <see cref="int"> representing the ID of the workout plan containing the day to which the exercise will be added.
        /// </param>
        /// <param name="dayId">
        /// A <see cref="int"> representing the ID of the workout day to which the exercise will be added.
        /// </param>
        /// <param name="request">
        /// A <see cref="AddExerciseToDayRequest"> containing the details of the exercise to be added to the workout day.
        /// </param>
        /// <returns>
        /// Returns a <see cref="Task{WorkoutDayExerciseResponse}"> representing the asynchronous operation, containing the details of the added exercise in the workout day.
        /// </returns>
        Task<WorkoutDayExerciseResponse> AddExerciseToDayAsync(Guid userId, int workoutPlanId, int dayId, AddExerciseToDayRequest request);

        /// <summary>
        /// Updates an existing exercise in the specified workout day of the workout plan for the user.
        /// </summary>
        /// <param name="userId">
        /// A <see cref="Guid"> for the user updating the exercise in the workout day.
        /// </param>
        /// <param name="workoutPlanId">
        /// A <see cref="int"> representing the ID of the workout plan containing the day in which the exercise will be updated.
        /// </param>
        /// <param name="dayId">
        /// A <see cref="int"> representing the ID of the workout day in which the exercise will be updated.
        /// </param>
        /// <param name="exerciseId">
        /// A <see cref="int"> representing the ID of the exercise to be updated in the workout day.
        /// </param>
        /// <param name="request">
        /// A <see cref="UpdateExerciseInDayRequest"> containing the updated details of the exercise in the workout day.
        /// </param>
        /// <returns>
        /// Returns a <see cref="Task{WorkoutDayExerciseResponse}"> representing the asynchronous operation, containing the details of the updated exercise in the workout day.
        /// </returns>
        Task<WorkoutDayExerciseResponse> UpdateExerciseInDayAsync(Guid userId, int workoutPlanId, int dayId, int exerciseId, UpdateExerciseInDayRequest request);

        /// <summary>
        /// Deletes an existing exercise from the specified workout day in the workout plan for the user.
        /// </summary>
        /// <param name="userId">
        /// A <see cref="Guid"> for the user deleting the exercise from the workout day.
        /// </param>
        /// <param name="workoutPlanId">
        /// A <see cref="int"> representing the ID of the workout plan containing the day from which the exercise will be deleted.
        /// </param>
        /// <param name="dayId">
        /// A <see cref="int"> representing the ID of the workout day from which the exercise will be deleted.
        /// </param>
        /// <param name="exerciseId">
        /// A <see cref="int"> representing the ID of the exercise to be deleted from the workout day.
        /// </param>
        /// <returns>
        /// Completes a <see cref="Task"> representing the asynchronous operation of deleting the exercise from the workout day.
        /// </returns>
        Task DeleteExerciseFromDayAsync(Guid userId, int workoutPlanId, int dayId, int exerciseId);

        /// <summary>
        /// Adds the specified workout plan to the user's list of favorite plans.
        /// </summary>
        /// <param name="userId">
        /// A <see cref="Guid"> for the user adding the workout plan to favorites.
        /// </param>
        /// <param name="workoutPlanId">
        /// A <see cref="int"> representing the ID of the workout plan to be added to the user's favorites.
        /// </param>
        /// <returns>
        /// Returns a <see cref="Task"> representing the asynchronous operation of adding the workout plan to the user's favorites.
        /// </returns>
        Task AddPlanToFavoritesAsync(Guid userId, int workoutPlanId);

        /// <summary>
        /// Removes the specified workout plan from the user's list of favorite plans.
        /// </summary>
        /// <param name="userId">
        /// A <see cref="Guid"> for the user removing the workout plan from favorites.
        /// </param>
        /// <param name="workoutPlanId">
        /// A <see cref="int"> representing the ID of the workout plan to be removed from the user's favorites.
        /// </param>
        /// <returns>
        /// Completes a <see cref="Task"> representing the asynchronous operation of removing the workout plan from the user's favorites.
        /// </returns>
        Task RemovePlanFromFavoritesAsync(Guid userId, int workoutPlanId);

        /// <summary>
        /// Sets the specified workout plan as the current plan for the user.
        /// </summary>
        /// <param name="userId">
        /// A <see cref="Guid"> for the user setting the current workout plan.
        /// </param>
        /// <param name="workoutPlanId">
        /// A <see cref="int"> representing the ID of the workout plan to be set as the user's current plan.
        /// </param>
        /// <returns>
        /// Completes a <see cref="Task"> representing the asynchronous operation of setting the workout plan as the user's current plan.
        /// </returns>
        Task SetUserCurrentPlanAsync(Guid userId, int workoutPlanId);

        /// <summary>
        /// Unsets the current workout plan for the user, if any.
        /// </summary>
        /// <param name="userId">
        /// A <see cref="Guid"> for the user unsetting the current workout plan.
        /// </param>
        /// <returns>
        /// Completes a <see cref="Task"> representing the asynchronous operation of unsetting the user's current workout plan.
        /// </returns>
        Task UnsetUserCurrentPlanAsync(Guid userId);
    }
}
