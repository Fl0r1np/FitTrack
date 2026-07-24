using FitTrack.Business.DTOs.Requests;
using FitTrack.Business.DTOs.Responses;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Services.Interfaces
{
    public interface IUserService
    {
        /// <summary>
        /// Gets the profile of a user by their ID.
        /// </summary>
        /// <param name="userId">
        /// A <see cref="Guid"/> representing the unique identifier of the user whose profile is to be retrieved.
        /// </param>
        /// <returns>
        /// Returns a <see cref="Task{UserResponse}"/> that represents the asynchronous operation. The task result contains a <see cref="UserResponse"/> object with the user's profile information.
        /// </returns>
        Task<UserResponse> GetProfileAsync(Guid userId);

        /// <summary>
        /// Updates the profile of a user with the provided information.
        /// </summary>
        /// <param name="userId">
        /// A <see cref="Guid"/> representing the unique identifier of the user whose profile is to be updated.
        /// </param>
        /// <param name="request">
        /// A <see cref="UpdateUserRequest"/> object containing the updated profile information for the user.
        /// </param>
        /// <returns>
        /// Returns a <see cref="Task{UserResponse}"/> that represents the asynchronous operation. The task result contains a <see cref="UserResponse"/> object with the updated user's profile information.
        /// </returns>
        Task<UserResponse> UpdateProfileAsync(Guid userId, UpdateUserRequest request);

        /// <summary>
        /// Uploads a profile picture for the specified user.
        /// </summary>
        /// <param name="userId">
        /// A <see cref="Guid"/> representing the unique identifier of the user for whom the profile picture is being uploaded.
        /// </param>
        /// <param name="fileStream">
        /// A <see cref="Stream"/> representing the file stream of the profile picture to be uploaded.
        /// </param>
        /// <param name="fileName">
        /// A <see cref="string"/> representing the name of the file being uploaded.
        /// </param>
        /// <returns>
        /// Returns a <see cref="Task{string}"/> that represents the asynchronous operation. The task result contains a <see cref="string"/> representing the URL of the uploaded profile picture.
        /// </returns>
        Task<string> UploadProfilePictureAsync(Guid userId, Stream fileStream, string fileName);
    }
}
