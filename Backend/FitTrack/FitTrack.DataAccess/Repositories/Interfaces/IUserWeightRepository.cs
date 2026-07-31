using FitTrack.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Repositories.Interfaces
{
    public interface IUserWeightRepository
    {
        /// <summary>
        /// Adds a new weight record for the user and updates the main User weight field.
        /// </summary>
        /// <param name="weightDomain">
        /// A UserBodyWeight object containing the weight details to be added.
        /// </param>
        /// <returns>
        /// Returns the added UserBodyWeight object after saving it to the database.
        /// </returns>
        Task<UserBodyWeight> AddWeightRecordAsync(UserBodyWeight weightDomain);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<UserBodyWeight> GetLastWeightRecordAsync(Guid userId);

        /// <summary>
        /// Retrieves the history of weight records for a user.
        /// </summary>
        /// <param name="userId">The user ID.</param>
        /// <returns>A list of UserBodyWeight records.</returns>
        Task<IEnumerable<UserBodyWeight>> GetWeightHistoryAsync(Guid userId);
    }
}
