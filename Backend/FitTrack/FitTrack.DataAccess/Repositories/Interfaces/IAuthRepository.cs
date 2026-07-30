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

        /// <summary>
        /// Generates a password reset token for the user with the specified email address.
        /// </summary>
        /// <param name="email">
        /// A string representing the email address of the user for whom the password reset token is to be generated.
        /// </param>
        /// <returns>
        /// Returns a <see cref="Task{String}"/> representing the asynchronous operation, with the generated password reset token as the result.
        /// </returns>
        Task<string> GeneratePasswordResetTokenAsync(string email);

        /// <summary>
        /// Resets the password for the user with the specified email address using the provided reset code and new password.
        /// </summary>
        /// <param name="email">
        /// A string representing the email address of the user whose password is to be reset.
        /// </param>
        /// <param name="resetCode">
        /// A string representing the password reset code/token that was generated for the user.
        /// </param>
        /// <param name="newPassword">
        /// A string representing the new password that the user wants to set for their account.
        /// </param>
        /// <returns>
        /// Returns a <see cref="Task"/> representing the asynchronous operation. If the password reset is successful, the task completes successfully; otherwise, it may throw an exception indicating the failure reason.
        /// </returns>
        Task ResetPasswordAsync(string email, string resetCode, string newPassword);

        /// <summary>
        /// Changes the password for the user with the specified ID, validating the current password first.
        /// </summary>
        /// <param name="userId">
        /// A string representing the unique identifier of the user whose password is to be changed.
        /// </param>
        /// <param name="currentPassword">
        /// A string representing the current password of the user.
        /// </param>
        /// <param name="newPassword">
        /// A string representing the new password that the user wants to set for their account.
        /// </param>
        /// <returns>
        /// Returns a <see cref="Task"/> representing the asynchronous operation. If the password change is successful, the task completes successfully; otherwise, it may throw an exception indicating the failure reason.
        /// </returns>
        Task ChangePasswordAsync(string userId, string currentPassword, string newPassword);

        /// <summary>
        /// Resends the email confirmation link to the user with the specified ID.
        /// Throws if the user is not found or if the email is already confirmed.
        /// </summary>
        /// <param name="userId">
        /// A string representing the unique identifier of the user to whom the email confirmation link should be resent.
        /// </param>
        /// <returns>
        /// Completes a <see cref="Task"/> representing the asynchronous operation. If the email confirmation link is successfully resent, the task completes successfully; otherwise, it may throw an exception indicating the failure reason.
        /// </returns>
        Task ResendConfirmationEmailAsync(string userId);

        /// <summary>
        /// Returns whether the email of the user with the specified ID is confirmed.
        /// </summary>
        /// <param name="userId">
        /// A string representing the unique identifier of the user whose email confirmation status is to be checked.
        /// </param>
        /// <returns>
        /// Returns a <see cref="Task{Boolean}"/> representing the asynchronous operation, with a boolean value indicating whether the user's email is confirmed.
        /// </returns>
        Task<bool> IsEmailConfirmedAsync(string userId);

        /// <summary>
        /// Returns the email address of the user with the specified ID.
        /// Throws if the user is not found.
        /// </summary>
        /// <param name="userId">
        /// A string representing the unique identifier of the user whose email address is to be retrieved.
        /// </param>
        /// <returns>
        /// Returns a <see cref="Task{String}"/> representing the asynchronous operation, with the user's email address as the result.
        /// </returns>  
        Task<string> GetUserEmailByIdAsync(string userId);
    }
}
