using FitTrack.Business.DTOs.Requests;
using FitTrack.Business.DTOs.Responses;
using FitTrack.Common.Exceptions;
using FitTrack.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;

namespace FitTrack.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {

        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterUserRequest request)
        {
            try
            {
                var result = await _authService.RegisterUserAsync(request);

                if (result == null)
                {
                    return BadRequest(new { message = "Registration failed." });
                }

                // Generate the email confirmation token
                var token = await _authService.GenerateEmailConfirmationTokenAsync(request.Email);

                // The token must be Base64Url encoded — Identity's "/confirmEmail" endpoint
                // expects it in this format and will decode it automatically on the other end.
                var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

                // Build the full confirmation URL pointing to Identity's built-in /confirmEmail endpoint
                var confirmationLink = $"{Request.Scheme}://{Request.Host}/confirmEmail?userId={result.Id}&code={encodedToken}";

                // Send the confirmation email
                await _authService.SendConfirmationEmailAsync(request.Email, result.FullName, confirmationLink);

                return Ok(new UserResponse
                {
                    Id = result.Id,
                    Email = result.Email,
                    FullName = result.FullName,
                    BirthDay = result.BirthDay,
                    Gender = result.Gender.ToString(),
                    WeightKg = result.WeightKg,
                    FitnessLevel = result.FitnessLevel

                });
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

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginUserRequest request)
        {

            try
            {

                var result = await _authService.LoginUserAsync(request);
                if (result == null)
                {
                    return BadRequest(new { message = "Login failed." });
                }
                return Ok(new UserResponse
                {
                    Id = result.Id,
                    Email = result.Email,
                    FullName = result.FullName,
                    BirthDay = result.BirthDay,
                    Gender = result.Gender.ToString(),
                    WeightKg = result.WeightKg,
                    FitnessLevel = result.FitnessLevel
                });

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


        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
        {
            await _authService.ForgotPasswordAsync(request.Email);
            
            return Ok(new { message = "If an account with this email exists, a password reset link has been sent." });
        }


        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
        {
            try
            {
                await _authService.ResetPasswordAsync(request.Email, request.ResetCode, request.NewPassword);
                
                return Ok(new { message = "Password has been reset successfully." });
            }
            catch (AuthRepositoryException ex)
            {
                return BadRequest(new { message = ex.Message, errors = ex.Errors });
            }
        }

    }
}
