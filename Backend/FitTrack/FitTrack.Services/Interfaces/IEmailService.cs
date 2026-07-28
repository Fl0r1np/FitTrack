using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Services.Interfaces
{
    public interface IEmailService
    {

        /// <summary>
        /// Sends a confirmation email to the specified email address with the provided user name and confirmation link.
        /// </summary>
        /// <param name="toEmail">
        /// A string representing the recipient's email address to which the confirmation email will be sent.
        /// </param>
        /// <param name="userName">
        /// A string representing the name of the user to whom the confirmation email is addressed.
        /// </param>
        /// <param name="confirmationLink">
        /// A string representing the link that the user can click to confirm their email address or complete a specific action.
        /// </param>
        /// <returns>
        /// Completes the asynchronous operation of sending the confirmation email.
        /// </returns>
        Task SendConfirmationEmailAsync(string toEmail, string userName, string confirmationLink);

        /// <summary>
        /// Sends a password reset email to the specified email address with the provided user name and reset link.
        /// </summary>
        /// <param name="toEmail">
        /// A string representing the recipient's email address to which the password reset email will be sent.
        /// </param>
        /// <param name="userName">
        /// A string representing the name of the user to whom the password reset email is addressed.
        /// </param>
        /// <param name="resetLink">
        /// A string representing the link that the user can click to reset their password or complete a specific action.
        /// </param>
        /// <returns>
        /// Completes the asynchronous operation of sending the password reset email.
        /// </returns>
        Task SendPasswordResetEmailAsync(string toEmail, string userName, string resetLink);

    }
}
