using FitTrack.Business.DTOs.Requests;
using FitTrack.Business.DTOs.Responses;
using FitTrack.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.RateLimiting;
using FluentValidation;

namespace FitTrack.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CaloriesController : ControllerBase
    {
        private readonly ICalorieService _calorieService;
        private readonly AbstractValidator<AddCalorieLogRequest> _validator;

        public CaloriesController(ICalorieService calorieService, AbstractValidator<AddCalorieLogRequest> validator)
        {
            _calorieService = calorieService;
            _validator = validator;
        }

        private Guid GetCurrentUserId()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (Guid.TryParse(userIdString, out Guid userId))
            {
                return userId;
            }
            throw new UnauthorizedAccessException("Invalid user token.");
        }

        [HttpPost]
        [EnableRateLimiting("CaloriesPolicy")]
        public async Task<ActionResult<DailyCalorieSummaryResponse>> AddCalorieLog([FromBody] AddCalorieLogRequest request)
        {
            var validationResult = await _validator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                return BadRequest(new { message = "Validation failed", errors = validationResult.Errors.Select(e => e.ErrorMessage) });
            }

            var userId = GetCurrentUserId();

            try
            {
                var response = await _calorieService.AddCalorieLogAsync(userId, request);
                return Ok(response);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An unexpected error occurred while adding the calorie log." });
            }
        }

        [HttpGet("summaries/today")]
        public async Task<ActionResult<DailyCalorieSummaryResponse>> GetTodaySummary()
        {
            var userId = GetCurrentUserId();
            try
            {
                var response = await _calorieService.GetTodaySummaryAsync(userId);
                return Ok(response);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An unexpected error occurred while fetching today's summary." });
            }
        }

        [HttpGet("summaries")]
        public async Task<ActionResult<List<DailyCalorieSummaryResponse>>> GetSummaries([FromQuery] int days = 7)
        {
            if (days <= 0 || days > 365)
            {
                return BadRequest("Days must be between 1 and 365.");
            }

            var userId = GetCurrentUserId();
            try
            {
                var response = await _calorieService.GetSummariesAsync(userId, days);
                return Ok(response);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An unexpected error occurred while fetching summaries." });
            }
        }
    }
}
