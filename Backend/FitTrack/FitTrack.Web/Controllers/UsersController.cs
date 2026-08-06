using FitTrack.Business.DTOs.Requests;
using FitTrack.Common.Exceptions;
using FitTrack.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using FluentValidation;

namespace FitTrack.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IUserWeightService _userWeightService;
        private readonly IAuthService _authService;
        private readonly AbstractValidator<UpdateUserRequest> _updateUserValidator;

        public UsersController(
            IUserService userService,
            IUserWeightService userWeightService,
            IAuthService authService,
            AbstractValidator<UpdateUserRequest> updateUserValidator
            )
        {
            _userService = userService;
            _userWeightService = userWeightService;
            _authService = authService;
            _updateUserValidator = updateUserValidator;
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

            var validationResult = await _updateUserValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                return BadRequest(new { message = "Validation failed", errors = validationResult.Errors.Select(e => e.ErrorMessage) });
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

        [HttpPost("{id}/weights")]
        [EnableRateLimiting("AuthPolicy")]
        public async Task<IActionResult> RecordWeight(Guid id, [FromBody] AddUserWeightRequest request)
        {
            if (!IsUserAuthorizedForAction(id))
            {
                return Forbid();
            }

            try
            {
                var response = await _userWeightService.RecordWeightAsync(id, request);
                return Ok(response);
            }
            catch (CustomValidationException ex)
            {
                return BadRequest(new { message = ex.Message, errors = ex.Errors });
            }
            catch (UserWeightRepositoryException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpGet("{id}/weights")]
        public async Task<IActionResult> GetWeightHistory(Guid id)
        {
            if (!IsUserAuthorizedForAction(id))
            {
                return Forbid();
            }

            var response = await _userWeightService.GetWeightHistoryAsync(id);
            return Ok(response);
        }

        [HttpGet("{id}/weights/stats")]
        public async Task<IActionResult> GetWeightStats(Guid id)
        {
            if (!IsUserAuthorizedForAction(id))
            {
                return Forbid();
            }

            var response = await _userWeightService.GetWeightStatsAsync(id);
            return Ok(response);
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

        // Helper to get the authenticated user's ID from JWT claims
        private string? GetCurrentUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier);

        [HttpPost("me/change-password")]
        [EnableRateLimiting("AuthPolicy")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { message = "User identity could not be determined." });
            }

            try
            {
                await _authService.ChangePasswordAsync(userId, request.CurrentPassword, request.NewPassword);
                return Ok(new { message = "Password changed successfully." });
            }
            catch (CustomValidationException ex)
            {
                return BadRequest(new { message = ex.Message, errors = ex.Errors });
            }
            catch (AuthRepositoryException ex)
            {
                return BadRequest(new { message = ex.Message, errors = ex.Errors });
            }
        }

        [HttpPost("me/resend-confirmation")]
        [EnableRateLimiting("AuthPolicy")]
        public async Task<IActionResult> ResendConfirmationEmail()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized(new { message = "User identity could not be determined." });
            }

            try
            {
                await _authService.ResendConfirmationEmailAsync(userId);
                return Ok(new { message = "Confirmation email sent successfully." });
            }
            catch (AuthRepositoryException ex)
            {
                return BadRequest(new { message = ex.Message, errors = ex.Errors });
            }
        }
    }
}
