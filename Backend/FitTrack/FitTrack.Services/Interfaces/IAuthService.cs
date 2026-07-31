using FitTrack.Business.DTOs.Requests;
using FitTrack.Business.DTOs.Responses;
using FitTrack.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Services.Interfaces
{
    public interface IAuthService
    {
        /// <summary>
        /// Registers a new user in the system based on the provided request data.
        /// </summary>
        /// <param name="request">
        /// A <see cref="RegisterUserRequest"/> object containing the user's registration details, such as email, password, full name, birthday, gender, weight, and fitness level.
        /// </param>
        /// <returns>
        /// Returns a <see cref="Task{LoginResponse}"/> representing the asynchronous operation, with the newly registered user and their JWT token.
        /// </returns>
        Task<LoginResponse> RegisterUserAsync(RegisterUserRequest request);

        /// <summary>
        /// Logs in a user based on the provided credentials in the request.
        /// </summary>
        /// <param name="request">
        /// A <see cref="LoginUserRequest"/> containing the user's email and password.
        /// </param>
        /// <returns>
        /// Returns a <see cref="Task{LoginResponse}"/> representing the asynchronous operation, with a response containing the JWT and User info if successful; otherwise, returns null.
        /// </returns>
        Task<LoginResponse> LoginUserAsync(LoginUserRequest request);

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
        /// Sends a confirmation email to the specified email address with the provided full name and confirmation link.
        /// </summary>
        /// <param name="email">
        /// A string representing the recipient's email address to which the confirmation email will be sent.
        /// </param>
        /// <param name="fullName">
        /// A string representing the full name of the user to whom the confirmation email is addressed.
        /// </param>
        /// <param name="confirmationLink">
        /// A string representing the link that the user can click to confirm their email address or complete a specific action.
        /// </param>
        /// <returns>
        /// Completes the asynchronous operation of sending the confirmation email.
        /// </returns>
        Task SendConfirmationEmailAsync(string email, string fullName, string confirmationLink);

        /// <summary>
        /// Sends a password reset email to the specified email address with the provided full name and reset link.
        /// </summary>
        /// <param name="email">
        /// A string representing the recipient's email address to which the password reset email will be sent.
        /// </param>
        /// <returns>
        /// Completes the asynchronous operation of sending the password reset email.
        /// </returns>
        Task ForgotPasswordAsync(string email);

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
        /// Completes the asynchronous operation of resetting the user's password. If the reset is successful, the user's password will be updated; otherwise, an exception may be thrown indicating the failure reason.
        /// </returns>
        Task ResetPasswordAsync(string email, string resetCode, string newPassword);

        /// <summary>
        /// Changes the password for the authenticated user, validating the current password first.
        /// </summary>
        /// <param name="userId">A string representing the unique identifier of the authenticated user.</param>
        /// <param name="currentPassword">A string representing the current password for verification.</param>
        /// <param name="newPassword">A string representing the new password for the user.</param>
        /// <returns>
        /// Completes the asynchronous operation of changing the user's password. If the current password is valid, the user's password will be updated to the new password; otherwise, an exception may be thrown indicating the failure reason.
        /// </returns>  
        Task ChangePasswordAsync(string userId, string currentPassword, string newPassword);

        /// <summary>
        /// Resends the email confirmation link to the authenticated user.
        /// Throws if the user does not exist or if the email is already confirmed.
        /// </summary>
        /// <param name="userId">A string representing the unique identifier of the authenticated user.</param>
        /// <returns>
        /// Completes the asynchronous operation of resending the email confirmation link. If the user exists and their email is not confirmed, a new confirmation email will be sent; otherwise, an exception may be thrown indicating the failure reason.
        /// </returns>  
        Task ResendConfirmationEmailAsync(string userId);

        /// <summary>
        /// Returns whether the email of the user with the specified ID is confirmed.
        /// </summary>
        /// <param name="userId">A string representing the unique identifier of the user.</param>
        /// <returns>
        /// Returns a <see cref="Task{bool}"/> representing the asynchronous operation, with a boolean result indicating whether the user's email is confirmed (true) or not (false).
        /// </returns>
        Task<bool> IsEmailConfirmedAsync(string userId);
    }
}
