using FitTrack.Business.DTOs.Requests;
using FitTrack.Common.Exceptions;
using FitTrack.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FitTrack.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProfile(Guid id)
        {
            if (!IsUserAuthorizedForAction(id))
            {
                return Forbid();
            }

            try
            {
                var profile = await _userService.GetProfileAsync(id);

                return Ok(profile);
            }
            catch (UserRepositoryException ex)
            {
                return BadRequest(new { message = ex.Message, errors = ex.Errors });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProfile(Guid id, [FromBody] UpdateUserRequest request)
        {
            if (!IsUserAuthorizedForAction(id))
            {
                return Forbid();
            }

            try
            {
                var updatedProfile = await _userService.UpdateProfileAsync(id, request);
                return Ok(updatedProfile);
            }
            catch (UserRepositoryException ex)
            {
                return BadRequest(new { message = ex.Message, errors = ex.Errors });
            }
        }

        [HttpPost("{id}/profile-picture")]
        public async Task<IActionResult> UploadProfilePicture(Guid id, IFormFile file)
        {
            if (!IsUserAuthorizedForAction(id))
            {
                return Forbid();
            }

            if (file == null || file.Length == 0)
            {
                return BadRequest(new { message = "No file uploaded." });
            }

            // Basic validation for image type
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
            {
                return BadRequest(new { message = "Invalid file type. Only JPG, JPEG, and PNG are allowed." });
            }

            try
            {
                using var stream = file.OpenReadStream();
                var relativeUrl = await _userService.UploadProfilePictureAsync(id, stream, file.FileName);

                return Ok(new { ProfilePictureUrl = relativeUrl });
            }
            catch (UserRepositoryException ex)
            {
                return BadRequest(new { message = ex.Message, errors = ex.Errors });
            }
        }

        // Helper method to ensure the logged-in user is only accessing their own data
        private bool IsUserAuthorizedForAction(Guid requestedId)
        {
            var loggedInUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            if (string.IsNullOrEmpty(loggedInUserId))
            {
                return false;
            }

            return loggedInUserId.Equals(requestedId.ToString(), StringComparison.OrdinalIgnoreCase);
        }
    }
}
