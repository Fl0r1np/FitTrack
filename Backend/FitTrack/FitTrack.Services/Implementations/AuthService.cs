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
        private readonly AbstractValidator<RegisterUserRequest> _validator;

        public AuthService(IAuthRepository authRepository, AbstractValidator<RegisterUserRequest> validator)
        {
            _authRepository = authRepository;
            _validator = validator;
        }

        public async Task<User> RegisterUserAsync(RegisterUserRequest request)
        {
            
            // Validate the request data
            var valResult = _validator.Validate(request);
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
    }
}
