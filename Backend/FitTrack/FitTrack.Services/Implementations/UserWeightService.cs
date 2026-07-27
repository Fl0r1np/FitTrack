using FitTrack.Business.DTOs.Requests;
using FitTrack.Business.DTOs.Responses;
using FitTrack.Common.Exceptions;
using FitTrack.DataAccess.Repositories.Interfaces;
using FitTrack.Domain.Entities;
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
    public class UserWeightService : IUserWeightService
    {
        private readonly ILogger<UserWeightService> _logger;
        private readonly IUserWeightRepository _userWeightRepository;
        private readonly IUserService _userService;
        private readonly AbstractValidator<AddUserWeightRequest> _validator;

        public UserWeightService(
            ILogger<UserWeightService> logger,
            IUserWeightRepository userWeightRepository,
            IUserService userService,
            AbstractValidator<AddUserWeightRequest> validator)
        {
            _logger = logger;
            _userWeightRepository = userWeightRepository;
            _userService = userService;
            _validator = validator;
        }

        public async Task<UserResponse> RecordWeightAsync(Guid userId, AddUserWeightRequest request)
        {
            _logger.LogInformation("Attempting to record weight for user {UserId}", userId);

            // Validate the request basic fields
            var valResult = _validator.Validate(request);
            if (!valResult.IsValid)
            {
                _logger.LogWarning("Validation failed for AddUserWeightRequest for user {UserId}", userId);
                var errors = valResult.Errors.Select(e => e.ErrorMessage).ToList();
                throw new CustomValidationException("Validation failed", errors);
            }

            // Validate RecordedAt logic against database
            var lastRecord = await _userWeightRepository.GetLastWeightRecordAsync(userId);
            if (lastRecord != null && request.RecordedAt <= lastRecord.RecordedAt)
            {
                _logger.LogWarning("RecordedAt validation failed. Request date {ReqDate} is not strictly greater than last record date {LastDate}", request.RecordedAt, lastRecord.RecordedAt);
                throw new CustomValidationException("Validation failed", new List<string> 
                { 
                    $"The recorded date must be strictly after the most recent recorded date ({lastRecord.RecordedAt:O})." 
                });
            }

            // Map to domain
            var domainWeight = new UserBodyWeight
            {
                UserId = userId,
                WeightKg = request.WeightKg,
                RecordedAt = request.RecordedAt,
                Notes = string.IsNullOrWhiteSpace(request.Notes) ? "None" : request.Notes
            };

            // Save via repository
            await _userWeightRepository.AddWeightRecordAsync(domainWeight);

            // Return updated profile
            var result = await _userService.GetProfileAsync(userId);

            _logger.LogInformation("Successfully recorded weight for user {UserId}", userId);

            return result;

        }
    }
}
