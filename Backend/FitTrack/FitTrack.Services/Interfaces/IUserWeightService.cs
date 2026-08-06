using FitTrack.Business.DTOs.Requests;
using FitTrack.Business.DTOs.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Services.Interfaces
{
    public interface IUserWeightService
    {
        /// <summary>
        /// Records a new weight entry for the specified user.
        /// </summary>
        /// <param name="userId">
        /// A unique identifier for the user whose weight is being recorded.
        /// </param>
        /// <param name="request">
        /// A request object containing the weight data to be recorded, including the weight in kilograms and any optional notes.
        /// </param>
        /// <returns>
        /// Returns a <see cref="UserResponse"/> object containing the updated user information after the weight entry has been recorded.
        /// </returns>
        Task<UserResponse> RecordWeightAsync(Guid userId, AddUserWeightRequest request);

        /// <summary>
        /// Retrieves the weight history for the specified user.
        /// </summary>
        /// <param name="userId">
        /// A unique identifier for the user whose weight history is being retrieved.
        /// </param>
        /// <returns>
        /// Returns an <see cref="IEnumerable{BodyWeightResponse}"/> object containing the weight history for the specified user.
        /// </returns>
        Task<IEnumerable<BodyWeightResponse>> GetWeightHistoryAsync(Guid userId);

        /// <summary>
        /// Retrieves weight statistics for the specified user.
        /// </summary>
        /// <param name="userId">
        /// A unique identifier for the user whose weight statistics are being retrieved.
        /// </param>
        /// <returns>
        /// Returns a <see cref="BodyWeightStatsResponse"/> object containing the weight statistics for the specified user.
        /// </returns>
        Task<BodyWeightStatsResponse> GetWeightStatsAsync(Guid userId);
    }
}
