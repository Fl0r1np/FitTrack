using FitTrack.Common.Exceptions;
using FitTrack.DataAccess.Mappers;
using FitTrack.DataAccess.Models;
using FitTrack.DataAccess.Repositories.Interfaces;
using FitTrack.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Repositories.Implementations
{
    public class AuthRepository : IAuthRepository
    {

        private readonly ILogger<AuthRepository> _logger;
        private readonly UserManager<UserEM> _userManager;
        private readonly IEntityMapper<User, UserEM> _userMapper;

        public AuthRepository(ILogger<AuthRepository> logger, UserManager<UserEM> userManager, IEntityMapper<User, UserEM> userMapper)
        {
            _logger = logger;
            _userManager = userManager;
            _userMapper = userMapper;
        }

        public async Task<User> RegisterUserAsync(User user, string password)
        {

            try
            {

                // Map the domain User entity to the UserEM model
                var userEM = _userMapper.ToModel(user);

                // Attempt to create the user using UserManager
                var result = await _userManager.CreateAsync(userEM, password);

                if (!result.Succeeded)
                {
                    // Map each Identity error code to a user-friendly message
                    var errors = result.Errors
                        .Select(err => err.Description)
                        .ToList();

                    // Warning: Log the errors for debugging purposes
                    _logger.LogWarning("User registration failed for email {Email}. Errors: {Errors}",
                        user.Email,
                        errors
                        );

                    // If the creation failed, throw an exception with the error details
                    throw new AuthRepositoryException("User registration failed.", errors);
                }

                var createdUser = await _userManager.FindByEmailAsync(user.Email);

                return _userMapper.ToDomain(createdUser);
            }
            catch (Exception ex) when (ex is not AuthRepositoryException)
            {
                throw new AuthRepositoryException("An unexpected database error occurred during user registration.", ex);
            }

        }

        public async Task<User> LoginUserAsync(string email, string password)
        {
            try
            {
                // Attempt to find the user by email
                var userEM = await _userManager.FindByEmailAsync(email);
                if (userEM == null)
                {
                    // Warning: Log the failed login attempt for debugging purposes
                    _logger.LogWarning("Login attempt failed for email {Email}. User not found.", email);

                    throw new AuthRepositoryException("Invalid email or password.");
                }

                // Check if the provided password is valid for the found user
                var passwordValid = await _userManager.CheckPasswordAsync(userEM, password);
                if (!passwordValid)
                {
                    // Warning: Log the failed login attempt for debugging purposes
                    _logger.LogWarning("Login attempt failed for email {Email}. Invalid password.", email);

                    throw new AuthRepositoryException("Invalid email or password.");
                }

                // If the user is found and the password is valid, return the mapped domain User entity
                return _userMapper.ToDomain(userEM);

            }
            catch (Exception ex) when (ex is not AuthRepositoryException)
            {
                throw new AuthRepositoryException("An unexpected database error occurred during user login.", ex);
            }
        }

        public async Task<string> GenerateEmailConfirmationTokenAsync(string email)
        {
            var userEM = await _userManager.FindByEmailAsync(email);

            if (userEM == null) {

                // Warning: Log the failed attempt to generate a confirmation token for debugging purposes
                _logger.LogWarning("Email confirmation token generation failed for email {Email}. User not found.", email);

                throw new AuthRepositoryException("User not found.");
            }

            // UserManager generates a cryptographically secure token tied to this user.
            // Identity will validate this token when the user clicks the confirmation link.
            return await _userManager.GenerateEmailConfirmationTokenAsync(userEM);
        }

        public async Task<string> GeneratePasswordResetTokenAsync(string email)
        {
            var userEM = await _userManager.FindByEmailAsync(email);


            if (userEM == null)
            {
                _logger.LogWarning("Password reset token generation failed for {Email}. User not found.", email);
                throw new AuthRepositoryException("User not found.");
            }


            return await _userManager.GeneratePasswordResetTokenAsync(userEM);
        }

        public async Task ResetPasswordAsync(string email, string resetCode, string newPassword)
        {

            var userEM = await _userManager.FindByEmailAsync(email);
            
            if (userEM == null)
            {
                _logger.LogWarning("Password reset failed for {Email}. User not found.", email);
                throw new AuthRepositoryException("User not found.");
            }

            // Decode the Base64Url token
            var decodedCode = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(resetCode));
            
            var result = await _userManager.ResetPasswordAsync(userEM, decodedCode, newPassword);
            
            if (!result.Succeeded)
            {
                var errors = result.Errors
                    .Select(err => err.Description)
                    .ToList();
                _logger.LogWarning("Password reset failed for {Email}. Errors: {Errors}", email, errors);
                throw new AuthRepositoryException("Password reset failed.", errors);
            }

        }

        public async Task ChangePasswordAsync(string userId, string currentPassword, string newPassword)
        {
            try
            {
                var userEM = await _userManager.FindByIdAsync(userId);
                if (userEM == null)
                {
                    _logger.LogWarning("Change password failed. User with id {UserId} not found.", userId);
                    throw new AuthRepositoryException("User not found.");
                }

                var passwordValid = await _userManager.CheckPasswordAsync(userEM, currentPassword);
                if (!passwordValid)
                {
                    _logger.LogWarning("Change password failed for user {UserId}. Current password is incorrect.", userId);
                    throw new AuthRepositoryException("Incorrect current password.", new List<string> { "The current password you entered is incorrect." });
                }

                var result = await _userManager.ChangePasswordAsync(userEM, currentPassword, newPassword);
                if (!result.Succeeded)
                {
                    var errors = result.Errors.Select(err => err.Description).ToList();
                    _logger.LogWarning("Change password failed for user {UserId}. Errors: {Errors}", userId, errors);
                    throw new AuthRepositoryException("Password change failed.", errors);
                }

                _logger.LogInformation("Password changed successfully for user {UserId}.", userId);
            }
            catch (Exception ex) when (ex is not AuthRepositoryException)
            {
                throw new AuthRepositoryException("An unexpected database error occurred during password change.", ex);
            }
        }

        public async Task ResendConfirmationEmailAsync(string userId)
        {
            try
            {
                var userEM = await _userManager.FindByIdAsync(userId);
                if (userEM == null)
                {
                    _logger.LogWarning("Resend confirmation email failed. User with id {UserId} not found.", userId);
                    throw new AuthRepositoryException("User not found.");
                }

                if (await _userManager.IsEmailConfirmedAsync(userEM))
                {
                    _logger.LogWarning("Resend confirmation email skipped for user {UserId}. Email is already confirmed.", userId);
                    throw new AuthRepositoryException("Email is already confirmed.");
                }

                _logger.LogInformation("Resend confirmation email validation passed for user {UserId}.", userId);
                // Actual token generation + email sending is handled by the service layer
            }
            catch (Exception ex) when (ex is not AuthRepositoryException)
            {
                throw new AuthRepositoryException("An unexpected database error occurred during confirmation email resend.", ex);
            }
        }

        public async Task<bool> IsEmailConfirmedAsync(string userId)
        {
            var userEM = await _userManager.FindByIdAsync(userId);
            if (userEM == null)
            {
                throw new AuthRepositoryException("User not found.");
            }
            return await _userManager.IsEmailConfirmedAsync(userEM);
        }

        public async Task<string> GetUserEmailByIdAsync(string userId)
        {
            var userEM = await _userManager.FindByIdAsync(userId);
            if (userEM == null)
            {
                _logger.LogWarning("GetUserEmailByIdAsync failed. User with id {UserId} not found.", userId);
                throw new AuthRepositoryException("User not found.");
            }
            return userEM.Email ?? string.Empty;
        }
    }
}
