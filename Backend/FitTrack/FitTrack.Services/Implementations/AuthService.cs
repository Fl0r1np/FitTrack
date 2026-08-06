using FitTrack.Business.DTOs.Requests;
using FitTrack.Business.DTOs.Responses;
using FitTrack.Common.Exceptions;
using FitTrack.Common.Settings;
using FitTrack.DataAccess.Models;
using FitTrack.DataAccess.Repositories.Interfaces;
using FitTrack.Domain.Entities;
using FitTrack.Domain.Enums;
using FitTrack.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Services.Implementations
{
    public class AuthService : IAuthService
    {

        private readonly ILogger<AuthService> _logger;
        private readonly IAuthRepository _authRepository;
        private readonly AbstractValidator<RegisterUserRequest> _registerValidator;
        private readonly AbstractValidator<LoginUserRequest> _loginValidator;
        private readonly IEmailService _emailService;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;
        private readonly ClientSettings _clientSettings;
        private readonly FileStorageSettings _fileStorageSettings;

        public AuthService(
            ILogger<AuthService> logger,
            IAuthRepository authRepository,
            AbstractValidator<RegisterUserRequest> registerValidator,
            AbstractValidator<LoginUserRequest> loginValidator,
            IEmailService emailService,
            IOptions<ClientSettings> clientSettings,
            IJwtTokenGenerator jwtTokenGenerator,
            IOptions<FileStorageSettings> fileStorageSettings
            )
        {
            _logger = logger;
            _authRepository = authRepository;
            _registerValidator = registerValidator;
            _loginValidator = loginValidator;
            _emailService = emailService;
            _clientSettings = clientSettings.Value;
            _jwtTokenGenerator = jwtTokenGenerator;
            _fileStorageSettings = fileStorageSettings.Value;
        }

        public async Task<LoginResponse> RegisterUserAsync(RegisterUserRequest request)
        {

            _logger.LogInformation("Attempting to register user with email: {Email}", request.Email);

            var valResult = _registerValidator.Validate(request);
            if (!valResult.IsValid)
            {

                // Warning
                _logger.LogWarning("Validation failed for user registration with email: {Email}. Errors: {Errors}",
                    request.Email,
                    valResult.Errors.Select(e => e.ErrorMessage)
                    );

                var errors = valResult.Errors.Select(e => e.ErrorMessage).ToList();
                throw new CustomValidationException("Validation failed", errors);
            }

            // Create a new User object from the request data
            var newUser = new User
            {
                Email = request.Email,
                FullName = request.FullName,
                BirthDay = request.BirthDay,
                Gender = request.Gender,
                WeightKg = request.WeightKg,
                HeightCm = request.HeightCm,
                FitnessLevel = request.FitnessLevel
            };

            var user = await _authRepository.RegisterUserAsync(newUser, request.Password);

            // Log the successful registration
            _logger.LogInformation("User registered successfully. UserId: {UserId}, Email: {Email}", user.Id, user.Email);

            // Generate JWT for the newly registered user
            var userEm = new UserEM
            {
                Id = user.Id,
                Email = user.Email,
                FullName = user.FullName
            };
            var token = _jwtTokenGenerator.GenerateToken(userEm);

            var userResponse = new UserResponse
            {
                Id = user.Id,
                Email = user.Email,
                FullName = user.FullName,
                BirthDay = user.BirthDay,
                Gender = user.Gender.ToString(),
                WeightKg = user.WeightKg,
                HeightCm = user.HeightCm,
                FitnessLevel = user.FitnessLevel
            };

            return new LoginResponse
            {
                Token = token,
                User = userResponse
            };
        }

        public async Task<LoginResponse> LoginUserAsync(LoginUserRequest request)
        {

            _logger.LogInformation("Attempting to login user with email: {Email}", request.Email);

            var valResult = _loginValidator.Validate(request);

            if (!valResult.IsValid)
            {
                // Warning
                _logger.LogWarning("Validation failed for user login with email: {Email}. Errors: {Errors}",
                    request.Email,
                    valResult.Errors.Select(e => e.ErrorMessage)
                    );

                var errors = valResult.Errors.Select(e => e.ErrorMessage).ToList();
                throw new CustomValidationException("Validation failed", errors);
            }

            // Call the repository method to login the user
            var user = await _authRepository.LoginUserAsync(request.Email, request.Password);

            // Construct UserEM required by token generator
            var userEm = new UserEM
            {
                Id = user.Id,
                Email = user.Email,
                FullName = user.FullName
            };
            var token = _jwtTokenGenerator.GenerateToken(userEm);

            var userResponse = new UserResponse
            {
                Id = user.Id,
                Email = user.Email,
                FullName = user.FullName,
                BirthDay = user.BirthDay,
                Gender = user.Gender.ToString(),
                WeightKg = user.WeightKg,
                HeightCm = user.HeightCm,
                FitnessLevel = user.FitnessLevel,
                ProfilePictureUrl = string.IsNullOrEmpty(user.ProfilePictureUrl) ? null : $"{_fileStorageSettings.ProfilePicturesRelativeUrl}/{user.ProfilePictureUrl}",
                EmailConfirmed = await _authRepository.IsEmailConfirmedAsync(user.Id.ToString())
            };

            var result = new LoginResponse
            {
                Token = token,
                User = userResponse
            };

            // Log the successful validation
            _logger.LogInformation("User logged in successfully. UserId: {UserId}, Email: {Email}", user.Id, user.Email);

            return result;

        }

        public async Task<string> GenerateEmailConfirmationTokenAsync(string email)
        {
            _logger.LogInformation("Attempting to generate email confirmation token for email: {Email}", email);

            var result = await _authRepository.GenerateEmailConfirmationTokenAsync(email);

            _logger.LogInformation("Email confirmation token generated successfully for email: {Email}", email);

            return result;
        }

        public async Task SendConfirmationEmailAsync(string email, string fullName, string confirmationLink)
        {
            _logger.LogInformation("Attempting to send confirmation email to: {Email}", email);

            await _emailService.SendConfirmationEmailAsync(email, fullName, confirmationLink);

            _logger.LogInformation("Confirmation email sent successfully to: {Email}", email);

        }

        public async Task ForgotPasswordAsync(string email)
        {
            _logger.LogInformation("Password reset requested for {Email}", email);

            try
            {
                var token = await _authRepository.GeneratePasswordResetTokenAsync(email);

                var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

                var resetLink = $"{_clientSettings.BaseUrl}{_clientSettings.ResetPasswordPath}" + $"?email={Uri.EscapeDataString(email)}&code={encodedToken}";

                await _emailService.SendPasswordResetEmailAsync(email, email, resetLink);

                _logger.LogInformation("Password reset email sent to {Email}", email);
            }
            catch (AuthRepositoryException)
            {
                _logger.LogWarning("Password reset requested for unknown email {Email}. Returning silently.", email);
            }
        }

        public async Task ResetPasswordAsync(string email, string resetCode, string newPassword)
        {

            _logger.LogInformation("Password reset attempt for {Email}", email);

            await _authRepository.ResetPasswordAsync(email, resetCode, newPassword);

            _logger.LogInformation("Password reset successfully for {Email}", email);

        }

        public async Task ChangePasswordAsync(string userId, string currentPassword, string newPassword)
        {
            _logger.LogInformation("Password change attempt for user {UserId}", userId);

            await _authRepository.ChangePasswordAsync(userId, currentPassword, newPassword);

            _logger.LogInformation("Password changed successfully for user {UserId}", userId);
        }

        public async Task ResendConfirmationEmailAsync(string userId)
        {
            _logger.LogInformation("Resend confirmation email attempt for user {UserId}", userId);

            // Validate: user must exist and email must not already be confirmed
            await _authRepository.ResendConfirmationEmailAsync(userId);

            // Get the user's email address and send the confirmation email
            var email = await _authRepository.GetUserEmailByIdAsync(userId);

            var token = await _authRepository.GenerateEmailConfirmationTokenAsync(email);

            var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

            // Build confirmation link pointing to Identity's built-in /confirmEmail endpoint
            var confirmationLink = $"{_clientSettings.BaseUrl}/confirmEmail?userId={userId}&code={encodedToken}";

            await _emailService.SendConfirmationEmailAsync(email, email, confirmationLink);

            _logger.LogInformation("Confirmation email resent successfully to {Email} for user {UserId}", email, userId);
        }

        public async Task<bool> IsEmailConfirmedAsync(string userId)
        {
            return await _authRepository.IsEmailConfirmedAsync(userId);
        }
    }
}
