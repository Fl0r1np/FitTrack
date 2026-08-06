using FitTrack.Business.DTOs.Requests;
using FitTrack.Common.Exceptions;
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
    public class WorkoutPlanServiceTests
    {
        private readonly Mock<IWorkoutPlanRepository> _mockPlanRepo;
        private readonly Mock<IExerciseRepository> _mockExerciseRepo;
        private readonly Mock<ILogger<WorkoutPlanService>> _mockLogger;
        private readonly WorkoutPlanService _sut;

        public WorkoutPlanServiceTests()
        {
            _mockPlanRepo = new Mock<IWorkoutPlanRepository>();
            _mockExerciseRepo = new Mock<IExerciseRepository>();
            _mockLogger = new Mock<ILogger<WorkoutPlanService>>();
            _sut = new WorkoutPlanService(_mockLogger.Object, _mockPlanRepo.Object, _mockExerciseRepo.Object);
        }

        [Fact]
        public async Task GetWorkoutPlanByIdAsync_ReturnsPlan_WhenUserIsAuthor()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var planId = 1;
            var plan = new WorkoutPlan { Id = planId, AuthorId = userId, IsPublic = false };
            _mockPlanRepo.Setup(r => r.GetWorkoutPlanByIdAsync(planId)).ReturnsAsync(plan);

            // Act
            var result = await _sut.GetWorkoutPlanByIdAsync(userId, planId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(planId, result.Id);
        }

        [Fact]
        public async Task GetWorkoutPlanByIdAsync_ThrowsForbidden_WhenUserIsNotAuthorAndPlanIsPrivate()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var authorId = Guid.NewGuid();
            var planId = 1;
            var plan = new WorkoutPlan { Id = planId, AuthorId = authorId, IsPublic = false };
            _mockPlanRepo.Setup(r => r.GetWorkoutPlanByIdAsync(planId)).ReturnsAsync(plan);

            // Act & Assert
            await Assert.ThrowsAsync<ForbiddenException>(() => _sut.GetWorkoutPlanByIdAsync(userId, planId));
        }

        [Fact]
        public async Task UpdateWorkoutPlanAsync_ThrowsForbidden_WhenUserIsNotAuthor()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var authorId = Guid.NewGuid();
            var planId = 1;
            var plan = new WorkoutPlan { Id = planId, AuthorId = authorId, IsPublic = false };
            _mockPlanRepo.Setup(r => r.GetWorkoutPlanByIdAsync(planId)).ReturnsAsync(plan);

            var request = new UpdateWorkoutPlanRequest { Name = "New Name" };

            // Act & Assert
            await Assert.ThrowsAsync<ForbiddenException>(() => _sut.UpdateWorkoutPlanAsync(userId, planId, request));
        }
    }
}
