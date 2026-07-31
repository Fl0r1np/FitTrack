using FitTrack.Domain.Entities;
using FitTrack.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Repositories.Interfaces
{
    public interface IUserGoalRepository
    {
        /// <summary>
        /// Adds a new user goal for a specific user.
        /// </summary>
        /// <param name="goal">
        /// A <see cref="UserGoal"/> object containing the details of the goal to be added.
        /// </param>
        /// <returns>
        /// Returns a <see cref="Task{UserGoal}"/> representing the asynchronous operation, with the added <see cref="UserGoal"/> object as the result.
        /// </returns>
        Task<UserGoal> AddGoalAsync(UserGoal goal);

        /// <summary>
        /// Retrieves a user goal by its unique identifier and the associated user's identifier.
        /// </summary>
        /// <param name="id">
        /// A <see cref="int"/> representing the unique identifier of the goal to be retrieved.
        /// </param>
        /// <param name="userId">
        /// A <see cref="Guid"/> representing the unique identifier of the user to whom the goal belongs.
        /// </param>
        /// <returns>
        /// Returns a <see cref="Task{UserGoal}"/> representing the asynchronous operation, with the retrieved <see cref="UserGoal"/> object as the result.
        /// </returns>
        Task<UserGoal> GetGoalByIdAsync(int id, Guid userId);

        /// <summary>
        /// Retrieves the active goal for a specific user.
        /// </summary>
        /// <param name="userId">
        /// A <see cref="Guid"/> representing the unique identifier of the user whose active goal is to be retrieved.
        /// </param>
        /// <returns>
        /// Returns a <see cref="Task{UserGoal}"/> representing the asynchronous operation, with the retrieved <see cref="UserGoal"/> object as the result.
        /// </returns>
        Task<UserGoal> GetActiveGoalAsync(Guid userId);

        /// <summary>
        /// Retrieves a list of user goals for a specific user based on the provided status, with support for pagination.
        /// </summary>
        /// <param name="userId">
        /// A <see cref="Guid"/> representing the unique identifier of the user whose goals are to be retrieved.
        /// </param>
        /// <param name="status">
        /// A <see cref="UserGoalStatus"/> representing the status of the goals to be retrieved.
        /// </param>
        /// <param name="skip">
        /// A <see cref="int"/> representing the number of goals to skip.
        /// </param>
        /// <param name="take">
        /// A <see cref="int"/> representing the number of goals to retrieve.
        /// </param>
        /// <returns>
        /// Returns a <see cref="Task{List{UserGoal}}"/> representing the asynchronous operation, with the retrieved list of <see cref="UserGoal"/> objects as the result.
        /// </returns>
        Task<List<UserGoal>> GetGoalsByStatusAsync(Guid userId, UserGoalStatus status, int skip, int take);

        /// <summary>
        /// Retrieves all goals for a specific user.
        /// </summary>
        /// <param name="userId">
        /// A <see cref="Guid"/> representing the unique identifier of the user whose goals are to be retrieved.
        /// </param>
        /// <returns>
        /// Returns a <see cref="Task{List{UserGoal}}"/> representing the asynchronous operation, with the retrieved list of <see cref="UserGoal"/> objects as the result.
        /// </returns>
        Task<List<UserGoal>> GetAllGoalsAsync(Guid userId);

        /// <summary>
        /// Updates an existing user goal with new information.
        /// </summary>
        /// <param name="goal">
        /// A <see cref="UserGoal"/> object containing the updated details of the goal.
        /// </param>
        /// <returns>
        /// Returns a <see cref="Task{UserGoal}"/> representing the asynchronous operation, with the updated <see cref="UserGoal"/> object as the result.
        /// </returns>
        Task<UserGoal> UpdateGoalAsync(UserGoal goal);
    }
}
