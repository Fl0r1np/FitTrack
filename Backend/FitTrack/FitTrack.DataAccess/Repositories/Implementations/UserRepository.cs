using FitTrack.Common.Exceptions;
using FitTrack.DataAccess.Mappers;
using FitTrack.DataAccess.Models;
using FitTrack.DataAccess.Repositories.Interfaces;
using FitTrack.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Repositories.Implementations
{
    public class UserRepository : IUserRepository
    {
        private readonly ILogger<AuthRepository> _logger;
        private readonly UserManager<UserEM> _userManager;
        private readonly IEntityMapper<User, UserEM> _userMapper;

        public UserRepository(
            ILogger<AuthRepository> logger,
            UserManager<UserEM> userManager,
            IEntityMapper<User, UserEM> userMapper
            )
        {
            _logger = logger;
            _userManager = userManager;
            _userMapper = userMapper;
        }

        public async Task<User> GetUserByIdAsync(Guid userId)
        {
            var userModel = await _userManager.FindByIdAsync(userId.ToString());

            if (userModel == null)
            {
                // Warning
                _logger.LogWarning("User with ID {UserId} not found.", userId);

                throw new UserRepositoryException($"User with ID {userId} not found.");
            }

            return _userMapper.ToDomain(userModel);
        }

        public async Task<User> UpdateUserAsync(User user)
        {
            var userModel = await _userManager.FindByIdAsync(user.Id.ToString());

            if (userModel == null)
            {
                // Warning
                _logger.LogWarning("User with ID {UserId} not found for update.", user.Id);

                throw new UserRepositoryException("User not found.");
            }

            // Update the user model with the new values
            userModel.FullName = user.FullName;
            userModel.BirthDay = user.BirthDay;
            userModel.Gender = user.Gender;
            userModel.WeightKg = user.WeightKg;
            userModel.HeightCm = user.HeightCm;
            userModel.FitnessLevel = user.FitnessLevel;
            userModel.ProfilePictureFilename = user.ProfilePictureUrl;

            var result = await _userManager.UpdateAsync(userModel);

            if (!result.Succeeded)
            {
                var errors = result.Errors
                       .Select(err => err.Description)
                       .ToList();

                _logger.LogError("Failed to update user with ID {UserId}. Errors: {Errors}",
                    user.Id,
                    errors);

                throw new UserRepositoryException($"Failed to update user: {errors}");
            }

            return _userMapper.ToDomain(userModel);
        }
    }
}
