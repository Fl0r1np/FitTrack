using FitTrack.Business.DTOs.Requests;
using FitTrack.Business.DTOs.Responses;
using FitTrack.Common.Exceptions;
using FitTrack.DataAccess.Repositories.Interfaces;
using FitTrack.Domain.Entities;
using FitTrack.Services.Implementations;
using FitTrack.Services.Interfaces;
using FluentValidation;
using FluentValidation.Results;
using FitTrack.Business.Validators;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace FitTrack.Tests.Unit
{
    public class UserWeightServiceTests
    {
        private readonly Mock<ILogger<UserWeightService>> _mockLogger;
        private readonly Mock<IUserWeightRepository> _mockRepository;
        private readonly Mock<IUserService> _mockUserService;
        private readonly AddUserWeightRequestValidator _validator;
        private readonly UserWeightService _service;

        public UserWeightServiceTests()
        {
            _mockLogger = new Mock<ILogger<UserWeightService>>();
            _mockRepository = new Mock<IUserWeightRepository>();
            _mockUserService = new Mock<IUserService>();
            _validator = new FitTrack.Business.Validators.AddUserWeightRequestValidator();

            _service = new UserWeightService(
                _mockLogger.Object,
                _mockRepository.Object,
                _mockUserService.Object,
                _validator);
        }

        [Fact]
        public async Task RecordWeightAsync_WhenValidationFails_ThrowsCustomValidationException()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var request = new AddUserWeightRequest { WeightKg = 0 }; // Invalid
            
            // Act & Assert
            var ex = await Assert.ThrowsAsync<CustomValidationException>(() => _service.RecordWeightAsync(userId, request));
            Assert.Contains("Weight must be greater than 0.", ex.Errors);
        }

        [Fact]
        public async Task RecordWeightAsync_WhenChronologicalCheckFails_ThrowsCustomValidationException()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var request = new AddUserWeightRequest { WeightKg = 80 };
            
            var futureDate = DateTime.UtcNow.AddMinutes(5);
            var lastRecord = new UserBodyWeight { RecordedAt = futureDate };
            
            _mockRepository.Setup(r => r.GetLastWeightRecordAsync(userId)).ReturnsAsync(lastRecord);

            // Act & Assert
            var ex = await Assert.ThrowsAsync<CustomValidationException>(() => _service.RecordWeightAsync(userId, request));
            Assert.Contains(ex.Errors, e => e.Contains("The recorded date must be strictly after the most recent recorded date"));
        }

        [Fact]
        public async Task GetWeightStatsAsync_WhenNoHistory_ReturnsNulls()
        {
            // Arrange
            var userId = Guid.NewGuid();
            _mockRepository.Setup(r => r.GetWeightHistoryAsync(userId)).ReturnsAsync(new List<UserBodyWeight>());

            // Act
            var result = await _service.GetWeightStatsAsync(userId);

            // Assert
            Assert.Null(result.LowestWeightKg);
            Assert.Null(result.HighestWeightKg);
        }

        [Fact]
        public async Task GetWeightStatsAsync_WhenHistoryExists_ReturnsMinMax()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var history = new List<UserBodyWeight>
            {
                new UserBodyWeight { WeightKg = 90 },
                new UserBodyWeight { WeightKg = 85 },
                new UserBodyWeight { WeightKg = 88 }
            };
            _mockRepository.Setup(r => r.GetWeightHistoryAsync(userId)).ReturnsAsync(history);

            // Act
            var result = await _service.GetWeightStatsAsync(userId);

            // Assert
            Assert.Equal(85, result.LowestWeightKg);
            Assert.Equal(90, result.HighestWeightKg);
        }
    }
}
