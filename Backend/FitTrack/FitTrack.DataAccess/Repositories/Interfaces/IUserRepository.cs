using FitTrack.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Repositories.Interfaces
{
    public interface IUserRepository
    {
        /// <summary>
        /// Gets a user by their unique identifier.
        /// </summary>
        /// <param name="userId">
        /// A <see cref="Guid"/> representing the unique identifier of the user to retrieve.
        /// </param>
        /// <returns>
        /// Returns a <see cref="Task{User}"/> that represents the asynchronous operation. The task result contains the <see cref="User"/> object corresponding to the specified userId, or null if no user is found.
        /// </returns>
        Task<User> GetUserByIdAsync(Guid userId);

        /// <summary>
        /// Updates the information of an existing user in the data store.
        /// </summary>
        /// <param name="user">
        /// A <see cref="User"/> object containing the updated information for the user. The user must already exist in the data store.
        /// </param>
        /// <returns>
        /// Returns a <see cref="Task{User}"/> that represents the asynchronous operation. The task result contains the updated <see cref="User"/> object after the changes have been saved to the data store.
        /// </returns>
        Task<User> UpdateUserAsync(User user);
    }
}
