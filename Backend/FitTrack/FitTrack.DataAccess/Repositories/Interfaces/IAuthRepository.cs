using FitTrack.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Repositories.Interfaces
{
    public interface IAuthRepository
    {
        /// <summary>
        /// Registers a new user with the provided user details and password.
        /// </summary>
        /// <param name="user">
        /// A <see cref="User"/> object containing the user's details such as email, full name, birthday, gender, weight
        /// </param>
        /// <param name="password">
        /// The password for the new user account.
        /// </param>
        /// <returns>
        /// Returns a <see cref="Task{User}"/> representing the asynchronous operation, with the newly registered <see cref="User"/> object as the result.
        /// </returns>
        Task<User> RegisterUserAsync(User user, string password);

    }
}
