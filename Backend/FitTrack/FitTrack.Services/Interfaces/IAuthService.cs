using FitTrack.Business.DTOs.Requests;
using FitTrack.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Services.Interfaces
{
    public interface IAuthService
    {
        /// <summary>
        /// Registers a new user in the system based on the provided request data.
        /// </summary>
        /// <param name="request">
        /// A <see cref="RegisterUserRequest"/> object containing the user's registration details, such as email, password, full name, birthday, gender, weight, and fitness level.
        /// </param>
        /// <returns>
        /// Returns a <see cref="Task{User}"/> if the registration is successful, containing the newly created user entity. If the registration fails, it returns null.
        /// </returns>
        Task<User> RegisterUserAsync(RegisterUserRequest request);

    }
}
