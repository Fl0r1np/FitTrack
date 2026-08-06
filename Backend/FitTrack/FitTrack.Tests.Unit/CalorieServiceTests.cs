using FitTrack.Business.DTOs.Requests;
using FitTrack.DataAccess.Repositories.Interfaces;
using FitTrack.Domain.Entities;
using FitTrack.Domain.Enums;
using FitTrack.Services.Implementations;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace FitTrack.Tests.Unit
{
    public class CalorieServiceTests
    {
        private readonly Mock<IUserCalorieLogRepository> _calorieRepoMock;
        private readonly Mock<IUserGoalRepository> _goalRepoMock;
        private readonly Mock<IUserRepository> _userRepoMock;
        private readonly Mock<IUserWeightRepository> _weightRepoMock;
        private readonly Mock<ILogger<CalorieService>> _loggerMock;
        private readonly CalorieService _calorieService;

        public CalorieServiceTests()
        {
            _calorieRepoMock = new Mock<IUserCalorieLogRepository>();
            _goalRepoMock = new Mock<IUserGoalRepository>();
            _userRepoMock = new Mock<IUserRepository>();
            _weightRepoMock = new Mock<IUserWeightRepository>();
            _loggerMock = new Mock<ILogger<CalorieService>>();

            _calorieService = new CalorieService(
                _calorieRepoMock.Object,
                _goalRepoMock.Object,
                _userRepoMock.Object,
                _weightRepoMock.Object,
                _loggerMock.Object);
        }

        [Fact]
        public async Task AddCalorieLogAsync_ThrowsInvalidOperationException_WhenNoActiveGoal()
        {
            // Arrange
            var userId = Guid.NewGuid();
            _goalRepoMock.Setup(repo => repo.GetActiveGoalAsync(userId))
                .ReturnsAsync((UserGoal)null);

            var request = new AddCalorieLogRequest { CaloriesKcal = 500 };

            // Act & Assert
            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => _calorieService.AddCalorieLogAsync(userId, request));
            Assert.Equal("User does not have an active goal.", ex.Message);
        }

        [Fact]
        public async Task GetTodaySummaryAsync_ReturnsCorrectSummary()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var activeGoal = new UserGoal { GoalType = UserGoalType.WeightLoss };
            var user = new User { Id = userId, HeightCm = 180, WeightKg = 80, BirthDay = DateTime.UtcNow.AddYears(-30), Gender = Gender.Male, FitnessLevel = FitnessLevel.Beginner };
            var weightRecord = new UserBodyWeight { WeightKg = 78 };

            _goalRepoMock.Setup(repo => repo.GetActiveGoalAsync(userId)).ReturnsAsync(activeGoal);
            _userRepoMock.Setup(repo => repo.GetUserByIdAsync(userId)).ReturnsAsync(user);
            _weightRepoMock.Setup(repo => repo.GetLastWeightRecordAsync(userId)).ReturnsAsync(weightRecord);

            var logs = new List<UserCalorieLog>
            {
                new UserCalorieLog { CaloriesKcal = 500 },
                new UserCalorieLog { CaloriesKcal = 300 }
            };
            _calorieRepoMock.Setup(repo => repo.GetLogsByDateAsync(userId, It.IsAny<DateTime>())).ReturnsAsync(logs);

            // Act
            var summary = await _calorieService.GetTodaySummaryAsync(userId);

            // Assert
            Assert.NotNull(summary);
            Assert.Equal(800, summary.TotalCaloriesConsumed);
            Assert.True(summary.HasEntries);
            Assert.True(summary.DailyTarget > 0);
            Assert.True(summary.PercentageOfTarget > 0);
        }
    }
}
