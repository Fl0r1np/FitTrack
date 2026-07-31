using FitTrack.Business.DTOs.Requests;
using FitTrack.Business.DTOs.Responses;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FitTrack.Services.Interfaces
{
    public interface IUserGoalService
    {
        /// <summary>
        /// Creates a new goal for the user. If the user already has an active goal, it should return an error.
        /// </summary>
        /// <param name="userId">
        /// A unique identifier for the user for whom the goal is being created.
        /// </param>
        /// <param name="request">
        /// A <see cref="CreateUserGoalRequest"/> object containing the details of the goal to be created, such as the goal type, target weight, and target date.
        /// </param>
        /// <returns>
        /// Returns a <see cref="UserGoalResponse"/> object containing the details of the newly created goal, including its ID, status, and timestamps.
        /// </returns>
        Task<UserGoalResponse> CreateGoalAsync(Guid userId, CreateUserGoalRequest request);

        /// <summary>
        /// Retrieves the currently active goal for a specific user.
        /// </summary>
        /// <param name="userId">
        /// A unique identifier for the user whose active goal is being retrieved.
        /// </param>
        /// <returns>
        /// Returns a <see cref="UserGoalResponse"/> object containing the details of the active goal.
        /// </returns>
        Task<UserGoalResponse> GetActiveGoalAsync(Guid userId);

        /// <summary>
        /// Retrieves a paginated list of completed goals for a specific user.
        /// </summary>
        /// <param name="userId">
        /// A unique identifier for the user whose completed goals are being retrieved.
        /// </param>
        /// <param name="skip">
        /// The number of goals to skip before starting to retrieve the list.
        /// </param>
        /// <param name="take">
        /// The maximum number of goals to retrieve.
        /// </param>
        /// <returns>
        /// Returns a list of <see cref="UserGoalResponse"/> objects containing the details of the completed goals.
        /// </returns>
        Task<List<UserGoalResponse>> GetCompletedGoalsAsync(Guid userId, int skip, int take);

        /// <summary>
        /// Marks a specific goal as achieved for a user, allowing the user to provide additional notes about the achievement.
        /// </summary>
        /// <param name="userId">
        /// A unique identifier for the user whose goal is being marked as achieved.
        /// </param>
        /// <param name="goalId">
        /// The ID of the goal to be marked as achieved.
        /// </param>
        /// <param name="request">
        /// A <see cref="UpdateUserGoalStatusRequest"/> object containing the details of the achievement.
        /// </param>
        /// <returns>
        /// Returns a <see cref="UserGoalResponse"/> object containing the updated details of the goal.
        /// </returns>
        Task<UserGoalResponse> AchieveGoalAsync(Guid userId, int goalId, UpdateUserGoalStatusRequest request);

        /// <summary>
        /// Marks a specific goal as abandoned for a user, indicating that the user has decided to stop pursuing the goal.
        /// </summary>
        /// <param name="userId">
        /// A unique identifier for the user whose goal is being marked as abandoned.
        /// </param>
        /// <param name="goalId">
        /// The ID of the goal to be marked as abandoned.
        /// </param>
        /// <returns>
        /// Returns a <see cref="UserGoalResponse"/> object containing the updated details of the goal.
        /// </returns>
        Task<UserGoalResponse> AbandonGoalAsync(Guid userId, int goalId);

        /// <param name="userId">
        /// A unique identifier for the user whose goal statistics are being retrieved.
        /// </param>
        /// <returns>
        /// Returns a <see cref="UserGoalStatsResponse"/> object containing the statistical data about the user's goals.
        /// </returns>
        Task<UserGoalStatsResponse> GetGoalStatsAsync(Guid userId);
    }
}
