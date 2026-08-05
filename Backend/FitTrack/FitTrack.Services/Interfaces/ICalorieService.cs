using FitTrack.Business.DTOs.Requests;
using FitTrack.Business.DTOs.Responses;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FitTrack.Services.Interfaces
{
    public interface ICalorieService
    {
        /// <summary>
        /// Adds a calorie log entry for the specified user and returns the updated daily summary.
        /// </summary>
        /// <param name="userId">
        /// A <see cref="Guid"/> representing the unique identifier of the user for whom to add the calorie log.
        /// </param>
        /// <param name="request">
        /// An <see cref="AddCalorieLogRequest"/> object containing the details of the calorie log to be added.
        /// </param>
        /// <returns>
        /// Returns a <see cref="DailyCalorieSummaryResponse"/> object representing the updated daily summary.
        /// </returns>
        Task<DailyCalorieSummaryResponse> AddCalorieLogAsync(Guid userId, AddCalorieLogRequest request);

        /// <summary>
        /// Gets the daily calorie summary for the specified user for today.
        /// </summary>
        /// <param name="userId">
        /// A <see cref="Guid"/> representing the unique identifier of the user for whom to retrieve the daily calorie summary.
        /// </param>
        /// <returns>
        /// Returns a <see cref="DailyCalorieSummaryResponse"/> object representing the daily calorie summary.
        /// </returns>
        Task<DailyCalorieSummaryResponse> GetTodaySummaryAsync(Guid userId);

        /// <summary>
        /// Gets the daily calorie summaries for the specified user for the past specified number of days.
        /// </summary>
        /// <param name="userId">
        /// A <see cref="Guid"/> representing the unique identifier of the user for whom to retrieve the daily calorie summaries.
        /// </param>
        /// <param name="days">
        /// An <see cref="int"/> representing the number of days for which to retrieve the calorie summaries.
        /// </param>
        /// <returns>
        /// Returns a list of <see cref="DailyCalorieSummaryResponse"/> objects representing the daily calorie summaries.
        /// </returns>
        Task<List<DailyCalorieSummaryResponse>> GetSummariesAsync(Guid userId, int days);
    }
}
