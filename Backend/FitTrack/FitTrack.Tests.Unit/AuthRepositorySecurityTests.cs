using FitTrack.Common.Exceptions;
using FitTrack.DataAccess.Mappers;
using FitTrack.DataAccess.Models;
using FitTrack.DataAccess.Repositories.Implementations;
using FitTrack.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace FitTrack.Tests.Unit
{
    public class AuthRepositorySecurityTests
    {
        private readonly Mock<ILogger<AuthRepository>> _mockLogger;
        private readonly Mock<UserManager<UserEM>> _mockUserManager;
        private readonly Mock<IEntityMapper<User, UserEM>> _mockMapper;
        private readonly AuthRepository _repository;

        public AuthRepositorySecurityTests()
        {
            _mockLogger = new Mock<ILogger<AuthRepository>>();
            
            var store = new Mock<IUserStore<UserEM>>();
            _mockUserManager = new Mock<UserManager<UserEM>>(store.Object, null, null, null, null, null, null, null, null);
            
            _mockMapper = new Mock<IEntityMapper<User, UserEM>>();

            _repository = new AuthRepository(_mockLogger.Object, _mockUserManager.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task ChangePasswordAsync_ShouldReturnSuccess_WhenCredentialsAreValid()
        {
            // Arrange
            var userId = Guid.NewGuid().ToString();
            var userEM = new UserEM { Id = Guid.Parse(userId) };

            _mockUserManager.Setup(m => m.FindByIdAsync(userId)).ReturnsAsync(userEM);
            _mockUserManager.Setup(m => m.CheckPasswordAsync(userEM, "OldPass123!")).ReturnsAsync(true);
            _mockUserManager.Setup(m => m.ChangePasswordAsync(userEM, "OldPass123!", "NewPass123!"))
                            .ReturnsAsync(IdentityResult.Success);

            // Act
            var exception = await Record.ExceptionAsync(() => _repository.ChangePasswordAsync(userId, "OldPass123!", "NewPass123!"));

            // Assert
            Assert.Null(exception);
            _mockUserManager.Verify(m => m.ChangePasswordAsync(userEM, "OldPass123!", "NewPass123!"), Times.Once);
        }

        [Fact]
        public async Task ChangePasswordAsync_ShouldThrow_WhenCurrentPasswordIsIncorrect()
        {
            // Arrange
            var userId = Guid.NewGuid().ToString();
            var userEM = new UserEM { Id = Guid.Parse(userId) };

            _mockUserManager.Setup(m => m.FindByIdAsync(userId)).ReturnsAsync(userEM);
            _mockUserManager.Setup(m => m.CheckPasswordAsync(userEM, "WrongPass!")).ReturnsAsync(false);

            // Act
            var exception = await Assert.ThrowsAsync<AuthRepositoryException>(() => 
                _repository.ChangePasswordAsync(userId, "WrongPass!", "NewPass123!"));

            // Assert
            Assert.Equal("Incorrect current password.", exception.Message);
            _mockUserManager.Verify(m => m.ChangePasswordAsync(It.IsAny<UserEM>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task ChangePasswordAsync_ShouldThrow_WhenUserNotFound()
        {
            // Arrange
            var userId = Guid.NewGuid().ToString();

            _mockUserManager.Setup(m => m.FindByIdAsync(userId)).ReturnsAsync((UserEM)null);

            // Act
            var exception = await Assert.ThrowsAsync<AuthRepositoryException>(() => 
                _repository.ChangePasswordAsync(userId, "OldPass123!", "NewPass123!"));

            // Assert
            Assert.Equal("User not found.", exception.Message);
        }

        [Fact]
        public async Task ResendConfirmationEmailAsync_ShouldValidateSuccessfully_WhenEmailIsUnconfirmed()
        {
            // Arrange
            var userId = Guid.NewGuid().ToString();
            var userEM = new UserEM { Id = Guid.Parse(userId) };

            _mockUserManager.Setup(m => m.FindByIdAsync(userId)).ReturnsAsync(userEM);
            _mockUserManager.Setup(m => m.IsEmailConfirmedAsync(userEM)).ReturnsAsync(false);

            // Act
            var exception = await Record.ExceptionAsync(() => _repository.ResendConfirmationEmailAsync(userId));

            // Assert
            Assert.Null(exception); // Should not throw
        }

        [Fact]
        public async Task ResendConfirmationEmailAsync_ShouldThrow_WhenEmailIsAlreadyConfirmed()
        {
            // Arrange
            var userId = Guid.NewGuid().ToString();
            var userEM = new UserEM { Id = Guid.Parse(userId) };

            _mockUserManager.Setup(m => m.FindByIdAsync(userId)).ReturnsAsync(userEM);
            _mockUserManager.Setup(m => m.IsEmailConfirmedAsync(userEM)).ReturnsAsync(true);

            // Act
            var exception = await Assert.ThrowsAsync<AuthRepositoryException>(() => 
                _repository.ResendConfirmationEmailAsync(userId));

            // Assert
            Assert.Equal("Email is already confirmed.", exception.Message);
        }

        [Fact]
        public async Task ResendConfirmationEmailAsync_ShouldThrow_WhenUserNotFound()
        {
            // Arrange
            var userId = Guid.NewGuid().ToString();

            _mockUserManager.Setup(m => m.FindByIdAsync(userId)).ReturnsAsync((UserEM)null);

            // Act
            var exception = await Assert.ThrowsAsync<AuthRepositoryException>(() => 
                _repository.ResendConfirmationEmailAsync(userId));

            // Assert
            Assert.Equal("User not found.", exception.Message);
        }
    }
}
