using FitTrack.Business.DTOs.Requests;
using FitTrack.Common.Exceptions;
using FitTrack.DataAccess.Repositories.Interfaces;
using FitTrack.Domain.Entities;
using FitTrack.Domain.Enums;
using FitTrack.Services.Interfaces;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Services.Implementations
{
    public class AuthService : IAuthService
    {

        private readonly IAuthRepository _authRepository;
        private readonly AbstractValidator<RegisterUserRequest> _registerValidator;
        private readonly AbstractValidator<LoginUserRequest> _loginValidator;
        private readonly IEmailService _emailService;

        public AuthService(
            IAuthRepository authRepository,
            AbstractValidator<RegisterUserRequest> registerValidator,
            AbstractValidator<LoginUserRequest> loginValidator,
            IEmailService emailService
            )
        {
            _authRepository = authRepository;
            _registerValidator = registerValidator;
            _loginValidator = loginValidator;
            _emailService = emailService;
        }

        public async Task<User> RegisterUserAsync(RegisterUserRequest request)
        {
            
            // Validate the request data
            var valResult = _registerValidator.Validate(request);
            if (!valResult.IsValid)
            {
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

            // Call the repository method to register the user
            return await _authRepository.RegisterUserAsync(newUser, request.Password);

        }

        public async Task<User> LoginUserAsync(LoginUserRequest request)
        {

            // Validate the request data
            var valResult = _loginValidator.Validate(request);

            // If validation fails, throw a CustomValidationException with the validation errors
            if (!valResult.IsValid)
            {
                var errors = valResult.Errors.Select(e => e.ErrorMessage).ToList();
                throw new CustomValidationException("Validation failed", errors);
            }

            // Call the repository method to login the user
            return await _authRepository.LoginUserAsync(request.Email, request.Password);

        }

        public async Task<string> GenerateEmailConfirmationTokenAsync(string email)
        {
            return await _authRepository.GenerateEmailConfirmationTokenAsync(email);
        }

        public async Task SendConfirmationEmailAsync(string email, string fullName, string confirmationLink)
        {
            await _emailService.SendConfirmationEmailAsync(email, fullName, confirmationLink);
        }
    }
}
