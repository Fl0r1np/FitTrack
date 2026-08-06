using FitTrack.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Repositories.Interfaces
{
    public interface IUserCalorieLogRepository
    {
        /// <summary>
        /// Adds a new UserCalorieLog to the database.
        /// </summary>
        /// <param name="log">
        /// A <see cref="UserCalorieLog"/> object containing the details of the log to be added.
        /// </param>
        /// <returns>
        /// Returns the added <see cref="UserCalorieLog"/> object, including its generated Id.
        /// </returns>
        Task<UserCalorieLog> AddLogAsync(UserCalorieLog log);

        /// <summary>
        /// Retrieves all UserCalorieLogs for a specific user on a given date.
        /// </summary>
        /// <param name="userId">
        /// A <see cref="Guid"/> representing the unique identifier of the user whose logs are to be retrieved.
        /// </param>
        /// <param name="date">
        /// A <see cref="DateTime"/> object representing the specific date for which the logs are to be retrieved. Only logs that match this date will be returned.
        /// </param>
        /// <returns>
        /// Returns a list of <see cref="UserCalorieLog"/> objects that match the specified userId and date. If no logs are found, an empty list is returned.
        /// </returns>
        Task<List<UserCalorieLog>> GetLogsByDateAsync(Guid userId, DateTime date);

        /// <summary>
        /// Gets all UserCalorieLogs for a specific user within a specified date range.
        /// </summary>
        /// <param name="userId">
        /// A <see cref="Guid"/> representing the unique identifier of the user whose logs are to be retrieved.
        /// </param>
        /// <param name="startDate">
        /// A <see cref="DateTime"/> object representing the start date of the range for which the logs are to be retrieved.
        /// </param>
        /// <param name="endDate">
        /// A <see cref="DateTime"/> object representing the end date of the range for which the logs are to be retrieved.
        /// </param>
        /// <returns>
        /// Returns a list of <see cref="UserCalorieLog"/> objects that match the specified userId and date range. If no logs are found, an empty list is returned.
        /// </returns>

        Task<List<UserCalorieLog>> GetLogsByDateRangeAsync(Guid userId, DateTime startDate, DateTime endDate);
    }
}
