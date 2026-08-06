using FitTrack.Business.DTOs.Requests;
using FitTrack.Business.DTOs.Responses;
using FitTrack.Common.Exceptions;
using FitTrack.DataAccess.Repositories.Interfaces;
using FitTrack.Services.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using FitTrack.Common.Settings;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly ILogger<UserService> _logger;
        private readonly IUserRepository _userRepository;
        private readonly IAuthRepository _authRepository;
        private readonly FileStorageSettings _fileStorageSettings;

        public UserService(
            ILogger<UserService> logger,
            IUserRepository userRepository,
            IAuthRepository authRepository,
            IOptions<FileStorageSettings> fileStorageSettings
            )
        {
            _logger = logger;
            _userRepository = userRepository;
            _authRepository = authRepository;
            _fileStorageSettings = fileStorageSettings.Value;
        }

        public async Task<UserResponse> GetProfileAsync(Guid userId)
        {
            _logger.LogInformation("User's profile information fetch attempt for the user with id = {UserId}",userId);

            var user = await _userRepository.GetUserByIdAsync(userId);

            var response = new UserResponse
            {
                Id = user.Id,
                Email = user.Email,
                FullName = user.FullName,
                BirthDay = user.BirthDay,
                Gender = user.Gender.ToString(),
                WeightKg = user.WeightKg,
                HeightCm = user.HeightCm,
                FitnessLevel = user.FitnessLevel,
                ProfilePictureUrl = string.IsNullOrEmpty(user.ProfilePictureUrl) ? null : $"{_fileStorageSettings.ProfilePicturesRelativeUrl}/{user.ProfilePictureUrl}",
                EmailConfirmed = await _authRepository.IsEmailConfirmedAsync(userId.ToString())
            };

            _logger.LogInformation("User's profile information fetched successfully for the user with id = {UserId}", userId);

            return response;
        }

        public async Task<UserResponse> UpdateProfileAsync(Guid userId, UpdateUserRequest request)
        {
            _logger.LogInformation("User's profile update attempt for the user with id = {UserId}", userId);

            var user = await _userRepository.GetUserByIdAsync(userId);

            user.FullName = request.FullName;
            user.BirthDay = request.BirthDay;
            user.Gender = request.Gender;
            user.HeightCm = request.HeightCm;
            user.FitnessLevel = request.FitnessLevel;

            var updatedUser = await _userRepository.UpdateUserAsync(user);

            var result = new UserResponse
            {
                Id = updatedUser.Id,
                Email = updatedUser.Email,
                FullName = updatedUser.FullName,
                BirthDay = updatedUser.BirthDay,
                Gender = updatedUser.Gender.ToString(),
                WeightKg = updatedUser.WeightKg,
                HeightCm = updatedUser.HeightCm,
                FitnessLevel = updatedUser.FitnessLevel,
                ProfilePictureUrl = string.IsNullOrEmpty(updatedUser.ProfilePictureUrl) ? null : $"{_fileStorageSettings.ProfilePicturesRelativeUrl}/{updatedUser.ProfilePictureUrl}"
            };

            _logger.LogInformation("User's profile updated successfully for the user with id = {UserId}", userId);

            return result;
        }

        public async Task<string> UploadProfilePictureAsync(Guid userId, Stream fileStream, string fileName)
        {
            _logger.LogInformation("User's profile picture upload attempt for the user with id = {UserId}", userId);

            var user = await _userRepository.GetUserByIdAsync(userId);

            // Define the local path to save the file
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), _fileStorageSettings.ProfilePicturesUploadFolder);

            if (!Directory.Exists(uploadsFolder))
            {
                _logger.LogInformation("Uploads folder does not exist. Creating directory at {UploadsFolder}", uploadsFolder);

                Directory.CreateDirectory(uploadsFolder);
            }

            // Generate a unique filename to prevent overwriting
            var fileExtension = Path.GetExtension(fileName);
            var uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                _logger.LogInformation("Saving profile picture to {FilePath}", filePath);

                await fileStream.CopyToAsync(stream);
            }

            // We save only the unique file name to the DB
            user.ProfilePictureUrl = uniqueFileName;

            await _userRepository.UpdateUserAsync(user);

            _logger.LogInformation("User's profile picture uploaded successfully for the user with id = {UserId}", userId);

            // Return the fully constructed relative URL to the caller so they can use it immediately
            return $"{_fileStorageSettings.ProfilePicturesRelativeUrl}/{uniqueFileName}";
        }
    }
}
