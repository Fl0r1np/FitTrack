using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Services.Templates
{
    public static class EmailTemplates
    {

        /// <summary>
        /// Creates a confirmation email template with the provided user name and confirmation link.
        /// </summary>
        /// <param name="userName">
        /// A string representing the name of the user to whom the email will be sent.
        /// </param>
        /// <param name="confirmationLink">
        /// A string representing the URL that the user will click to confirm their email address.
        /// </param>
        /// <returns>
        /// Returns an instance of the EmailTemplate class containing the subject and HTML body for the confirmation email.
        /// </returns>
        public static EmailTemplate ConfirmationEmail(string userName, string confirmationLink)
        {

            var subject = "Confirm your FitTrack email";
            var htmlBody = $@"
                <!DOCTYPE html>
                <html lang=""en"">
                <head>
                  <meta charset=""UTF-8"" />
                  <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
                  <title>Confirm your FitTrack email</title>
                </head>
                <body style=""margin:0; padding:0; background-color:#f0f2f5; font-family:'Segoe UI', Arial, sans-serif;"">
                  <table width=""100%"" cellpadding=""0"" cellspacing=""0"" border=""0"" style=""background-color:#f0f2f5; padding: 40px 0;"">
                    <tr>
                      <td align=""center"">
                        <table width=""600"" cellpadding=""0"" cellspacing=""0"" border=""0""
                               style=""max-width:600px; width:100%; border-radius:12px; overflow:hidden; box-shadow: 0 4px 24px rgba(0,0,0,0.10);"">
                          <!-- HEADER -->
                            <tr>
                              <td align=""center"" style=""background-color:#1a1d2e; padding: 36px 40px 32px 40px;"">
                                <!-- Brand name: Fit (GREEN) + Track (WHITE) -->
                                <p style=""margin:0 0 10px 0;
                                           font-size:36px;
                                           font-weight:800;
                                           letter-spacing:2px;"">
                                  <span style=""color:#4ade80;"">Fit</span><span style=""color:#ffffff;"">Track</span>
                                </p>
                                <!-- Tagline -->
                                <p style=""margin:0;
                                           font-size:12px;
                                           color:#8b8fa8;
                                           letter-spacing:2px;
                                           text-transform:uppercase;"">
                                  Your fitness journey starts here
                                </p>
                              </td>
                            </tr>
                          <!-- CONTENT -->
                          <tr>
                            <td style=""background-color:#ffffff; padding: 48px 48px 36px 48px;"">
                              <p style=""margin:0 0 8px 0; font-size:13px; font-weight:600; color:#4ade80; text-transform:uppercase; letter-spacing:1px;"">
                                Email Confirmation
                              </p>
                              <h1 style=""margin:0 0 20px 0; font-size:28px; font-weight:700; color:#1a1d2e; line-height:1.3;"">
                                Welcome, {userName}! 👋
                              </h1>
                              <p style=""margin:0 0 28px 0; font-size:16px; color:#555e6d; line-height:1.7;"">
                                We're excited to have you on board. To activate your FitTrack account
                                and start tracking your fitness journey, please confirm your email address
                                by clicking the button below.
                              </p>
                              <!-- CTA Button -->
                              <table cellpadding=""0"" cellspacing=""0"" border=""0"" style=""margin: 0 auto 28px auto;"">
                                  <tr>
                                    <td align=""center""
                                        style=""border-radius:50px;
                                               background: linear-gradient(135deg, #22c55e, #16a34a);"">
                                      <a href=""{confirmationLink}""
                                         style=""display:inline-block;
                                                padding:16px 48px;
                                                font-size:16px;
                                                font-weight:700;
                                                color:#ffffff;
                                                text-decoration:none;
                                                border-radius:50px;
                                                background: linear-gradient(135deg, #22c55e, #16a34a);
                                                letter-spacing:0.3px;"">
                                        Confirm My Email
                                      </a>
                                    </td>
                                  </tr>
                                </table>
                              <hr style=""border:none; border-top:1px solid #f0f2f5; margin: 0 0 24px 0;"" />
                              <!-- Fallback link -->
                              <p style=""margin:0 0 8px 0; font-size:13px; color:#8b8fa8; line-height:1.6;"">
                                If the button doesn't work, copy and paste this link into your browser:
                              </p>
                              <p style=""margin:0 0 24px 0; font-size:12px; word-break:break-all;"">
                                <a href=""{confirmationLink}"" style=""color:#4ade80; text-decoration:underline;"">{confirmationLink}</a>
                              </p>
                              <!-- Info note -->
                              <table cellpadding=""0"" cellspacing=""0"" border=""0"" width=""100%""
                                     style=""background-color:#f8fafc; border-left:4px solid #4ade80; border-radius:4px;"">
                                <tr>
                                  <td style=""padding:14px 16px;"">
                                    <p style=""margin:0; font-size:13px; color:#555e6d; line-height:1.6;"">
                                      ⏱️ <strong>This link expires in 24 hours.</strong>
                                      If you didn't create a FitTrack account, you can safely ignore this email.
                                    </p>
                                  </td>
                                </tr>
                              </table>
                            </td>
                          </tr>
                          <!-- FOOTER -->
                          <tr>
                            <td align=""center"" style=""background-color:#1a1d2e; padding: 28px 40px;"">
                              <p style=""margin:0 0 8px 0; font-size:13px; color:#8b8fa8; line-height:1.6;"">
                                You're receiving this email because you signed up for FitTrack.
                              </p>
                              <p style=""margin:0; font-size:12px; color:#555e6d;"">
                                © 2026 FitTrack. All rights reserved.
                              </p>
                            </td>
                          </tr>
                        </table>
                      </td>
                    </tr>
                  </table>
                </body>
                </html>";

            var plainText = $@"
                Welcome to FitTrack, {userName}!
                Please confirm your email address by visiting the link below:
                {confirmationLink}
                This link expires in 24 hours.
                If you did not create a FitTrack account, you can safely ignore this email.
                © 2026 FitTrack. All rights reserved.
                ";


            return new EmailTemplate(subject, htmlBody, plainText);

        }


        /// <summary>
        /// Creates a password reset email template with the provided user name and reset link.
        /// </summary>
        /// <param name="userName">
        /// A string representing the name of the user to whom the email will be sent.
        /// </param>
        /// <param name="resetLink">
        /// A string representing the URL that the user will click to reset their password.
        /// </param>
        /// <returns>
        /// Returns an instance of the EmailTemplate class containing the subject and HTML body for the password reset email.
        /// </returns>
        public static EmailTemplate PasswordResetEmail(string userName, string resetLink)
        {

            var subject = "Reset your FitTrack password";
            var htmlBody = $@"
                <!DOCTYPE html>
                <html lang=""en"">
                <head>
                  <meta charset=""UTF-8"" />
                  <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
                  <title>Reset your FitTrack password</title>
                </head>
                <body style=""margin:0; padding:0; background-color:#f0f2f5; font-family:'Segoe UI', Arial, sans-serif;"">
                  <table width=""100%"" cellpadding=""0"" cellspacing=""0"" border=""0"" style=""background-color:#f0f2f5; padding: 40px 0;"">
                    <tr>
                      <td align=""center"">
                        <table width=""600"" cellpadding=""0"" cellspacing=""0"" border=""0""
                               style=""max-width:600px; width:100%; border-radius:12px; overflow:hidden; box-shadow: 0 4px 24px rgba(0,0,0,0.10);"">
                          <!-- HEADER -->
                            <tr>
                                <td align=""center"" style=""background-color:#1a1d2e; padding: 36px 40px 32px 40px;"">

                                <!-- Brand name: Fit (GREEN) + Track (WHITE) -->
                                <p style=""margin:0 0 10px 0;
                                            font-size:36px;
                                            font-weight:800;
                                            letter-spacing:2px;"">
                                    <span style=""color:#4ade80;"">Fit</span><span style=""color:#ffffff;"">Track</span>
                                </p>

                                <!-- Tagline -->
                                <p style=""margin:0;
                                            font-size:12px;
                                            color:#8b8fa8;
                                            letter-spacing:2px;
                                            text-transform:uppercase;"">
                                    Your fitness journey starts here
                                </p>

                                </td>
                            </tr>
                          <!-- CONTENT -->
                          <tr>
                            <td style=""background-color:#ffffff; padding: 48px 48px 36px 48px;"">
                              <p style=""margin:0 0 8px 0; font-size:13px; font-weight:600; color:#4ade80; text-transform:uppercase; letter-spacing:1px;"">
                                Password Reset
                              </p>
                              <h1 style=""margin:0 0 20px 0; font-size:28px; font-weight:700; color:#1a1d2e; line-height:1.3;"">
                                Hi, {userName} 👋
                              </h1>
                              <p style=""margin:0 0 28px 0; font-size:16px; color:#555e6d; line-height:1.7;"">
                                We received a request to reset your FitTrack password.
                                Click the button below to choose a new password.
                              </p>
                              <!-- CTA Button -->
                              <table cellpadding=""0"" cellspacing=""0"" border=""0"" style=""margin: 0 auto 28px auto;"">
                                  <tr>
                                    <td align=""center""
                                        style=""border-radius:50px;
                                               background: linear-gradient(135deg, #22c55e, #16a34a);"">
                                      <a href=""{resetLink}""
                                         style=""display:inline-block;
                                                padding:16px 48px;
                                                font-size:16px;
                                                font-weight:700;
                                                color:#ffffff;
                                                text-decoration:none;
                                                border-radius:50px;
                                                background: linear-gradient(135deg, #22c55e, #16a34a);
                                                letter-spacing:0.3px;"">
                                        Reset My Password
                                      </a>
                                    </td>
                                  </tr>
                                </table>
                              <hr style=""border:none; border-top:1px solid #f0f2f5; margin: 0 0 24px 0;"" />
                              <p style=""margin:0 0 8px 0; font-size:13px; color:#8b8fa8; line-height:1.6;"">
                                If the button doesn't work, copy and paste this link into your browser:
                              </p>
                              <p style=""margin:0 0 24px 0; font-size:12px; word-break:break-all;"">
                                <a href=""{resetLink}"" style=""color:#4ade80; text-decoration:underline;"">{resetLink}</a>
                              </p>
                              <table cellpadding=""0"" cellspacing=""0"" border=""0"" width=""100%""
                                     style=""background-color:#f8fafc; border-left:4px solid #4ade80; border-radius:4px;"">
                                <tr>
                                  <td style=""padding:14px 16px;"">
                                    <p style=""margin:0; font-size:13px; color:#555e6d; line-height:1.6;"">
                                      ⏱️ <strong>This link expires in 24 hours.</strong>
                                      If you didn't request a password reset, you can safely ignore this email.
                                      Your password will not change.
                                    </p>
                                  </td>
                                </tr>
                              </table>
                            </td>
                          </tr>
                          <!-- FOOTER -->
                          <tr>
                            <td align=""center"" style=""background-color:#1a1d2e; padding: 28px 40px;"">
                              <p style=""margin:0 0 8px 0; font-size:13px; color:#8b8fa8; line-height:1.6;"">
                                You're receiving this email because you requested a password reset on FitTrack.
                              </p>
                              <p style=""margin:0; font-size:12px; color:#555e6d;"">
                                © 2026 FitTrack. All rights reserved.
                              </p>
                            </td>
                          </tr>
                        </table>
                      </td>
                    </tr>
                  </table>
                </body>
                </html>";

            var plainText = $@"
                Hi {userName},
                We received a request to reset your FitTrack password.
                Visit the link below to choose a new password:
                {resetLink}
                This link expires in 24 hours.
                If you didn't request a password reset, you can safely ignore this email.
                © 2026 FitTrack. All rights reserved.
                ";


            return new EmailTemplate(subject, htmlBody, plainText);

        }

    }
}
