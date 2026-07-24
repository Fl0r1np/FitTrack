using FitTrack.Common.Exceptions;
using FitTrack.Common.Settings;
using FitTrack.DataAccess.Models;
using FitTrack.Services.Interfaces;
using FitTrack.Services.Templates;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Services.Implementations
{
    public class SmtpEmailSender : IEmailSender<UserEM>, IEmailService
    {

        private readonly ILogger<SmtpEmailSender> _logger;
        private readonly EmailSettings _emailSettings;

        public SmtpEmailSender(
            ILogger<SmtpEmailSender> logger,
            IOptions<EmailSettings> emailSettings
            )
        {
            _logger = logger;
            _emailSettings = emailSettings.Value;
        }

        // IEmailSender<UserEM> — called automatically by Identity
        public async Task SendConfirmationLinkAsync(UserEM user, string email, string confirmationLink)
           => await SendConfirmationEmailAsync(email, user.FullName, confirmationLink);
        public async Task SendPasswordResetLinkAsync(UserEM user, string email, string resetLink)
        {
            Console.WriteLine($">>> SmtpEmailSender.SendPasswordResetLinkAsync called for {email}");
            await SendPasswordResetEmailAsync(email, user.FullName, resetLink);
        }
        public Task SendPasswordResetCodeAsync(UserEM user, string email, string resetCode)
            => Task.CompletedTask; // OTP-style reset — not used


        // IEmailService — called by custom endpoints
        public async Task SendConfirmationEmailAsync(string toEmail, string userName, string confirmationLink)
        {

            // Log the email sending attempt
            _logger.LogInformation("Sending confirmation email to {Email} for user {UserName}", toEmail, userName);

            var template = EmailTemplates.ConfirmationEmail(userName, confirmationLink);
            await SendEmailAsync(toEmail, template.Subject, template.HtmlBody, template.PlainTextBody);

            // Log the successful email sending
            _logger.LogInformation("Confirmation email sent successfully to {Email} for user {UserName}", toEmail, userName);
        }

        public async Task SendPasswordResetEmailAsync(string toEmail, string userName, string resetLink)
        {
            // Log the email sending attempt
            _logger.LogInformation("Sending password reset email to {Email} for user {UserName}", toEmail, userName);

            var template = EmailTemplates.PasswordResetEmail(userName, resetLink);
            await SendEmailAsync(toEmail, template.Subject, template.HtmlBody, template.PlainTextBody);

            // Log the successful email sending
            _logger.LogInformation("Password reset email sent successfully to {Email} for user {UserName}", toEmail, userName);

        }

        /// <summary>
        /// Sends an email using SMTP with the specified recipient, subject, and HTML body.
        /// </summary>
        /// <param name="toEmail">
        /// A string representing the recipient's email address.
        /// </param>
        /// <param name="subject">
        /// A string representing the subject of the email.   
        /// </param>
        /// <param name="htmlBody">
        /// A string representing the HTML content of the email body.
        /// </param>
        /// <param name="plainTextBody">
        /// A string representing the plain text content of the email body.
        /// </param>
        /// <returns>
        /// Completed <see cref="Task"/> representing the asynchronous operation of sending the email.
        /// </returns>
        private async Task SendEmailAsync(string toEmail, string subject, string htmlBody, string plainTextBody)
        {
            try
            {

                using var smtpClient = new SmtpClient(_emailSettings.Host, _emailSettings.Port)
                {
                    // Network Credential
                    Credentials = new NetworkCredential(_emailSettings.SenderEmail, _emailSettings.Password),
                    // EnableSsl = true tells SmtpClient to use STARTTLS (required by Gmail on port 587)
                    EnableSsl = _emailSettings.EnableSsl
                };

                // Plain Text Main version
                using var mailMessage = new MailMessage
                {
                    From = new MailAddress(_emailSettings.SenderEmail, _emailSettings.SenderName),
                    Subject = subject,
                    Body = plainTextBody,
                    IsBodyHtml = false
                };

                // HTML Alternate version
                var htmlView = AlternateView.CreateAlternateViewFromString(
                    htmlBody,
                    null,
                    "text/html"
                );

                mailMessage.AlternateViews.Add(htmlView);
                mailMessage.To.Add(toEmail);

                await smtpClient.SendMailAsync(mailMessage);
            }

            catch (SmtpFailedRecipientException ex)
            {
                _logger.LogWarning(ex, "Failed to deliver email to {Recipient}. Error: {ErrorMessage}", ex.FailedRecipient, ex.Message);
                throw new SmtpEmailSenderException("The email could not be delivered to the recipient!");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "An error occurred while sending the email to {Recipient}. Error: {ErrorMessage}", toEmail, ex.Message);
                throw new SmtpEmailSenderException("An error occurred while sending the email!");
            }


        }

    }
}
