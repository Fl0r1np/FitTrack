using FitTrack.Business.DTOs.Requests;
using FitTrack.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace FitTrack.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class WorkoutPlansController : ControllerBase
    {
        private readonly IWorkoutPlanService _workoutPlanService;

        public WorkoutPlansController(IWorkoutPlanService workoutPlanService)
        {
            _workoutPlanService = workoutPlanService;
        }

        private Guid GetUserId()
        {
            return Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) 
                ?? throw new UnauthorizedAccessException("User ID claim not found."));
        }

        /// <summary>
        /// Creates a new workout plan for the authenticated user.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateWorkoutPlan([FromBody] CreateWorkoutPlanRequest request)
        {
            var userId = GetUserId();
            var result = await _workoutPlanService.CreateWorkoutPlanAsync(userId, request);
            return CreatedAtAction(nameof(GetWorkoutPlanById), new { id = result.Id }, result);
        }

        /// <summary>
        /// Gets a workout plan by its ID for the authenticated user.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetWorkoutPlanById(int id)
        {
            var userId = GetUserId();
            var result = await _workoutPlanService.GetWorkoutPlanByIdAsync(userId, id);
            return Ok(result);
        }

        /// <summary>
        /// Searches public workout plans based on the provided criteria.
        /// </summary>
        [HttpGet("search")]
        public async Task<IActionResult> SearchPublicWorkoutPlans([FromQuery] string searchTerm, [FromQuery] string category, [FromQuery] Guid? authorId, [FromQuery] int? dayOfWeek, [FromQuery] bool sortByDifficultyDesc = false, [FromQuery] int skip = 0, [FromQuery] int take = 10)
        {
            Guid userId = User.Identity?.IsAuthenticated == true ? GetUserId() : Guid.Empty;
            var result = await _workoutPlanService.SearchPublicWorkoutPlansAsync(userId, searchTerm, category, authorId, dayOfWeek, sortByDifficultyDesc, skip, take);
            return Ok(result);
        }

        /// <summary>
        /// Updates an existing workout plan for the authenticated user.
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateWorkoutPlan(int id, [FromBody] UpdateWorkoutPlanRequest request)
        {
            var userId = GetUserId();
            var result = await _workoutPlanService.UpdateWorkoutPlanAsync(userId, id, request);
            return Ok(result);
        }

        /// <summary>
        /// Deletes a workout plan for the authenticated user.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWorkoutPlan(int id)
        {
            var userId = GetUserId();
            await _workoutPlanService.DeleteWorkoutPlanAsync(userId, id);
            return NoContent();
        }

        /// <summary>
        /// Adds a new workout day to an existing workout plan for the authenticated user.
        /// </summary>
        [HttpPost("{id}/days")]
        public async Task<IActionResult> AddWorkoutDay(int id, [FromBody] AddWorkoutDayRequest request)
        {
            var userId = GetUserId();
            var result = await _workoutPlanService.AddWorkoutDayAsync(userId, id, request);
            return Ok(result);
        }

        /// <summary>
        /// Updates an existing workout day in a workout plan for the authenticated user.
        /// </summary>
        [HttpPut("{id}/days/{dayId}")]
        public async Task<IActionResult> UpdateWorkoutDay(int id, int dayId, [FromBody] UpdateWorkoutDayRequest request)
        {
            var userId = GetUserId();
            var result = await _workoutPlanService.UpdateWorkoutDayAsync(userId, id, dayId, request);
            return Ok(result);
        }

        /// <summary>
        /// Deletes a workout day from a workout plan for the authenticated user.
        /// </summary>
        [HttpDelete("{id}/days/{dayId}")]
        public async Task<IActionResult> DeleteWorkoutDay(int id, int dayId)
        {
            var userId = GetUserId();
            await _workoutPlanService.DeleteWorkoutDayAsync(userId, id, dayId);
            return NoContent();
        }

        /// <summary>
        /// Adds an exercise to a specific day in a workout plan for the authenticated user.
        /// </summary>
        [HttpPost("{id}/days/{dayId}/exercises")]
        public async Task<IActionResult> AddExerciseToDay(int id, int dayId, [FromBody] AddExerciseToDayRequest request)
        {
            var userId = GetUserId();
            var result = await _workoutPlanService.AddExerciseToDayAsync(userId, id, dayId, request);
            return Ok(result);
        }

        /// <summary>
        /// Updates an existing exercise in a specific day of a workout plan for the authenticated user.
        /// </summary>
        [HttpPut("{id}/days/{dayId}/exercises/{exerciseId}")]
        public async Task<IActionResult> UpdateExerciseInDay(int id, int dayId, int exerciseId, [FromBody] UpdateExerciseInDayRequest request)
        {
            var userId = GetUserId();
            var result = await _workoutPlanService.UpdateExerciseInDayAsync(userId, id, dayId, exerciseId, request);
            return Ok(result);
        }

        /// <summary>
        /// Deletes an exercise from a specific day in a workout plan for the authenticated user.
        /// </summary>
        [HttpDelete("{id}/days/{dayId}/exercises/{exerciseId}")]
        public async Task<IActionResult> DeleteExerciseFromDay(int id, int dayId, int exerciseId)
        {
            var userId = GetUserId();
            await _workoutPlanService.DeleteExerciseFromDayAsync(userId, id, dayId, exerciseId);
            return NoContent();
        }

        /// <summary>
        /// Gets the favorite workout plans of the authenticated user.
        /// </summary>
        [HttpGet("me/favorites")]
        public async Task<IActionResult> GetUserFavoritePlans()
        {
            var userId = GetUserId();
            var result = await _workoutPlanService.GetUserFavoritePlansAsync(userId);
            return Ok(result);
        }

        /// <summary>
        /// Adds a workout plan to the authenticated user's list of favorite plans.
        /// </summary>
        [HttpPost("me/favorites/{id}")]
        public async Task<IActionResult> AddPlanToFavorites(int id)
        {
            var userId = GetUserId();
            await _workoutPlanService.AddPlanToFavoritesAsync(userId, id);
            return NoContent();
        }

        /// <summary>
        /// Removes a workout plan from the authenticated user's list of favorite plans.
        /// </summary>
        [HttpDelete("me/favorites/{id}")]
        public async Task<IActionResult> RemovePlanFromFavorites(int id)
        {
            var userId = GetUserId();
            await _workoutPlanService.RemovePlanFromFavoritesAsync(userId, id);
            return NoContent();
        }

        /// <summary>
        /// Gets the workout plans authored by the authenticated user.
        /// </summary>
        [HttpGet("me/authored")]
        public async Task<IActionResult> GetUserAuthoredPlans()
        {
            var userId = GetUserId();
            var result = await _workoutPlanService.GetUserAuthoredPlansAsync(userId);
            return Ok(result);
        }

        /// <summary>
        /// Gets the current workout plan of the authenticated user.
        /// </summary>
        [HttpGet("me/current")]
        public async Task<IActionResult> GetUserCurrentPlan()
        {
            var userId = GetUserId();
            var result = await _workoutPlanService.GetUserCurrentPlanAsync(userId);
            return Ok(result);
        }

        /// <summary>
        /// Sets the current workout plan for the authenticated user.
        /// </summary>
        [HttpPut("me/current")]
        public async Task<IActionResult> SetUserCurrentPlan([FromBody] SetCurrentPlanRequest request)
        {
            var userId = GetUserId();
            await _workoutPlanService.SetUserCurrentPlanAsync(userId, request.WorkoutPlanId);
            return NoContent();
        }

        /// <summary>
        /// Unsets the current workout plan for the authenticated user.
        /// </summary>
        [HttpDelete("me/current")]
        public async Task<IActionResult> UnsetUserCurrentPlan()
        {
            var userId = GetUserId();
            await _workoutPlanService.UnsetUserCurrentPlanAsync(userId);
            return NoContent();
        }
    }
}
