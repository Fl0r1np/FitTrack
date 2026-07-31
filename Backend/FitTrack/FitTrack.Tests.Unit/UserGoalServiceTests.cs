using FitTrack.Business.DTOs.Requests;
using FitTrack.DataAccess.Repositories.Interfaces;
using FitTrack.Domain.Entities;
using FitTrack.Domain.Enums;
using FitTrack.Services.Implementations;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Threading.Tasks;
using Xunit;

namespace FitTrack.Tests.Unit
{
    public class UserGoalServiceTests
    {
        private readonly Mock<IUserGoalRepository> _mockRepo;
        private readonly Mock<IUserWeightRepository> _mockWeightRepo;
        private readonly Mock<ILogger<UserGoalService>> _mockLogger;
        private readonly UserGoalService _service;

        public UserGoalServiceTests()
        {
            _mockRepo = new Mock<IUserGoalRepository>();
            _mockWeightRepo = new Mock<IUserWeightRepository>();
            _mockLogger = new Mock<ILogger<UserGoalService>>();
            _service = new UserGoalService(_mockLogger.Object, _mockRepo.Object, _mockWeightRepo.Object);
        }

        [Fact]
        public async Task CreateGoalAsync_WithExistingActiveGoal_ThrowsInvalidOperationException()
        {
            var userId = Guid.NewGuid();
            _mockRepo.Setup(r => r.GetActiveGoalAsync(userId))
                     .ReturnsAsync(new UserGoal { Id = 1, Status = UserGoalStatus.Active });

            var request = new CreateUserGoalRequest { TargetWeightKg = 70, TargetDate = DateTime.UtcNow.AddDays(30) };

            await Assert.ThrowsAsync<InvalidOperationException>(() => _service.CreateGoalAsync(userId, request));
        }

        [Fact]
        public async Task AchieveGoalAsync_WhenGoalNotActive_ThrowsInvalidOperationException()
        {
            var userId = Guid.NewGuid();
            var goalId = 1;
            var goal = new UserGoal { Id = goalId, Status = UserGoalStatus.Achieved };

            _mockRepo.Setup(r => r.GetGoalByIdAsync(goalId, userId)).ReturnsAsync(goal);

            var request = new UpdateUserGoalStatusRequest { Status = UserGoalStatus.Achieved, Notes = "Done!" };

            await Assert.ThrowsAsync<InvalidOperationException>(() => _service.AchieveGoalAsync(userId, goalId, request));
        }
    }
}
