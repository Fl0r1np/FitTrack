using FitTrack.Business.DTOs.Requests;
using FitTrack.Business.DTOs.Responses;
using FitTrack.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using FluentValidation;
using FitTrack.Domain.Enums;

namespace FitTrack.Web.Controllers
{
    [ApiController]
    [Route("api/users/{userId}/goals")]
    [Authorize]
    public class UserGoalsController : ControllerBase
    {
        private readonly IUserGoalService _userGoalService;
        private readonly AbstractValidator<CreateUserGoalRequest> _createValidator;
        private readonly AbstractValidator<UpdateUserGoalStatusRequest> _updateValidator;

        public UserGoalsController(
            IUserGoalService userGoalService,
            AbstractValidator<CreateUserGoalRequest> createValidator,
            AbstractValidator<UpdateUserGoalStatusRequest> updateValidator)
        {
            _userGoalService = userGoalService;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
        }

        private bool IsUserAuthorizedForAction(Guid requestedUserId)
        {
            var tokenUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return tokenUserId != null && Guid.TryParse(tokenUserId, out Guid parsedTokenUserId) && parsedTokenUserId == requestedUserId;
        }

        [HttpPost]
        public async Task<IActionResult> CreateGoal(Guid userId, [FromBody] CreateUserGoalRequest request)
            {
            if (!IsUserAuthorizedForAction(userId)) return Forbid();

            var valResult = _createValidator.Validate(request);
            if (!valResult.IsValid)
            {
                var errors = valResult.Errors.Select(e => e.ErrorMessage).ToList();
                return BadRequest(new { message = "Validation failed", errors });
            }

            try
            {
                var response = await _userGoalService.CreateGoalAsync(userId, request);
                return Ok(response);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetGoals(Guid userId, [FromQuery] string status, [FromQuery] int skip = 0, [FromQuery] int take = 10)
        {
            if (!IsUserAuthorizedForAction(userId)) return Forbid();

            if (string.Equals(status, UserGoalStatus.Active.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                var response = await _userGoalService.GetActiveGoalAsync(userId);
                return response == null ? NotFound() : Ok(response);
            }
            else if (string.Equals(status, UserGoalStatus.Achieved.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                var response = await _userGoalService.GetCompletedGoalsAsync(userId, skip, take);
                return Ok(response);
            }

            return BadRequest(new { message = "Invalid status query parameter. Allowed values are 'active' or 'completed'." });
        }

        [HttpPatch("{goalId}")]
        public async Task<IActionResult> UpdateGoalStatus(Guid userId, int goalId, [FromBody] UpdateUserGoalStatusRequest request)
        {
            if (!IsUserAuthorizedForAction(userId)) return Forbid();

            var valResult = _updateValidator.Validate(request);
            if (!valResult.IsValid)
            {
                var errors = valResult.Errors.Select(e => e.ErrorMessage).ToList();
                return BadRequest(new { message = "Validation failed", errors });
            }

            try
            {
                UserGoalResponse response;
                if (request.Status == Domain.Enums.UserGoalStatus.Achieved)
                {
                    response = await _userGoalService.AchieveGoalAsync(userId, goalId, request);
                }
                else
                {
                    // Status is Abandoned
                    response = await _userGoalService.AbandonGoalAsync(userId, goalId);
                }

                return Ok(response);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpGet("stats")]
        public async Task<IActionResult> GetGoalStats(Guid userId)
        {
            if (!IsUserAuthorizedForAction(userId)) return Forbid();

            var response = await _userGoalService.GetGoalStatsAsync(userId);
            return Ok(response);
        }
    }
}
