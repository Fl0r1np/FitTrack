using FitTrack.Business.DTOs.Requests;
using FitTrack.Common.Exceptions;
using FitTrack.DataAccess.Repositories.Interfaces;
using FitTrack.Domain.Entities;
using FitTrack.Domain.Enums;
using FitTrack.Services.Interfaces;
using FluentValidation;
using Microsoft.Extensions.Logging;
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

        public AuthService(
            ILogger<AuthService> logger,
            IAuthRepository authRepository,
            AbstractValidator<RegisterUserRequest> registerValidator,
            AbstractValidator<LoginUserRequest> loginValidator,
            IEmailService emailService
            )
        {
            _logger = logger;
            _authRepository = authRepository;
            _registerValidator = registerValidator;
            _loginValidator = loginValidator;
            _emailService = emailService;
        }

        public async Task<User> RegisterUserAsync(RegisterUserRequest request)
        {

            // Log the attempt to register
            _logger.LogInformation("Attempting to register user with email: {Email}", request.Email);

            // Validate the request data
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
            var newUser = new User {
                Email = request.Email,
                FullName = request.FullName,
                BirthDay = request.BirthDay,
                Gender = Enum.Parse<Gender>(request.Gender, ignoreCase: true),
                WeightKg = request.WeightKg,
                FitnessLevel = request.FitnessLevel
            };

            var result = await _authRepository.RegisterUserAsync(newUser, request.Password);

            // Log the successful validation
            _logger.LogInformation("User registered successfully. UserId: {UserId}, Email: {Email}", result.Id, result.Email);

            // Call the repository method to register the user
            return result;

        }

        public async Task<User> LoginUserAsync(LoginUserRequest request)
        {

            // Log the attempt to login
            _logger.LogInformation("Attempting to login user with email: {Email}", request.Email);

            // Validate the request data
            var valResult = _loginValidator.Validate(request);

            // If validation fails, throw a CustomValidationException with the validation errors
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
            var result = await _authRepository.LoginUserAsync(request.Email, request.Password);

            // Log the successful validation
            _logger.LogInformation("User logged in successfully. UserId: {UserId}, Email: {Email}", result.Id, result.Email);

            return result;
        }

        public async Task<string> GenerateEmailConfirmationTokenAsync(string email)
        {
            // Log the attempt to generate an email confirmation token
            _logger.LogInformation("Attempting to generate email confirmation token for email: {Email}", email);

            var result = await _authRepository.GenerateEmailConfirmationTokenAsync(email);

            // Log the successful generation of the token
            _logger.LogInformation("Email confirmation token generated successfully for email: {Email}", email);

            return result;
        }

        public async Task SendConfirmationEmailAsync(string email, string fullName, string confirmationLink)
        {
            // Log the attempt to send a confirmation email
            _logger.LogInformation("Attempting to send confirmation email to: {Email}", email);

            await _emailService.SendConfirmationEmailAsync(email, fullName, confirmationLink);

            // Log the successful sending of the confirmation email
            _logger.LogInformation("Confirmation email sent successfully to: {Email}", email);

        }
    }
}
