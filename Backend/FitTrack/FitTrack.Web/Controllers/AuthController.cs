using FitTrack.Business.DTOs.Requests;
using FitTrack.Business.DTOs.Responses;
using FitTrack.Common.Exceptions;
using FitTrack.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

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
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An unexpected error occurred." });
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
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An unexpected error occurred." });
            }

        }
    }
}
