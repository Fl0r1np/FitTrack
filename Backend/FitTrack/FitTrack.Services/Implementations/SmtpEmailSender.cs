using FitTrack.Common.Settings;
using FitTrack.DataAccess.Models;
using FitTrack.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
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

        private readonly EmailSettings _emailSettings;

        public SmtpEmailSender(IOptions<EmailSettings> emailSettings)
        {
            _emailSettings = emailSettings.Value;
        }

        // IEmailSender<UserEM> — called automatically by Identity
        public async Task SendConfirmationLinkAsync(UserEM user, string email, string confirmationLink)
           => await SendConfirmationEmailAsync(email, user.FullName, confirmationLink);
        public async Task SendPasswordResetLinkAsync(UserEM user, string email, string resetLink)
            => await SendPasswordResetEmailAsync(email, user.FullName, resetLink);
        public Task SendPasswordResetCodeAsync(UserEM user, string email, string resetCode)
            => Task.CompletedTask; // OTP-style reset — not used


        // IEmailService — called by custom endpoints
        public async Task SendConfirmationEmailAsync(string toEmail, string userName, string confirmationLink)
        {
            var subject = "Confirm your FitTrack email";
            var body = $@"
                <h2>Welcome to FitTrack, {userName}!</h2>
                <p>Please confirm your email address by clicking the link below:</p>
                <p><a href='{confirmationLink}'>Confirm my email</a></p>
                <p>If you did not create an account, you can safely ignore this email.</p>
            ";
            await SendEmailAsync(toEmail, subject, body);
        }

        public async Task SendPasswordResetEmailAsync(string toEmail, string userName, string resetLink)
        {
            var subject = "Reset your FitTrack password";
            var body = $@"
                <h2>Password Reset Request</h2>
                <p>Hi {userName}, click the link below to reset your password:</p>
                <p><a href='{resetLink}'>Reset my password</a></p>
                <p>If you did not request this, you can safely ignore this email.</p>
            ";
            await SendEmailAsync(toEmail, subject, body);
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
        /// <returns>
        /// Completed <see cref="Task"/> representing the asynchronous operation of sending the email.
        /// </returns>
        private async Task SendEmailAsync(string toEmail, string subject, string htmlBody)
        {

            using var smtpClient = new SmtpClient(_emailSettings.Host, _emailSettings.Port)
            {
                // Network Credential
                Credentials = new NetworkCredential(_emailSettings.SenderEmail, _emailSettings.Password),
                // EnableSsl = true tells SmtpClient to use STARTTLS (required by Gmail on port 587)
                EnableSsl = _emailSettings.EnableSsl
            };

            // Mail Message
            using var mailMessage = new MailMessage
            {
                From = new MailAddress(_emailSettings.SenderEmail, _emailSettings.SenderName),
                Subject = subject,
                Body = htmlBody,
                IsBodyHtml = true  // We're sending HTML, not plain text
            };

            mailMessage.To.Add(toEmail);
            await smtpClient.SendMailAsync(mailMessage);

        }
    }
}
