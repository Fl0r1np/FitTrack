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

        /// <summary>
        /// Logs in a user with the provided email and password.
        /// </summary>
        /// <param name="email">
        /// User's email address used for login.
        /// </param>
        /// <param name="password">
        /// User's password used for login.
        /// </param>
        /// <returns>
        /// Returns a <see cref="Task{User}"/> representing the asynchronous operation, with the logged-in <see cref="User"/> object as the result if login is successful; otherwise, return null.
        /// </returns>
        Task<User> LoginUserAsync(string email, string password);

        /// <summary>
        /// Generates an email confirmation token for the user with the specified email address.
        /// </summary>
        /// <param name="email">
        /// A string representing the email address of the user for whom the email confirmation token is to be generated.
        /// </param>
        /// <returns>
        /// Returns a <see cref="Task{String}"/> representing the asynchronous operation, with the generated email confirmation token as the result.
        /// </returns>
        Task<string> GenerateEmailConfirmationTokenAsync(string email);

    }
}
