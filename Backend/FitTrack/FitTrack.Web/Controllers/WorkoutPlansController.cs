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

        [HttpPost]
        public async Task<IActionResult> CreateWorkoutPlan([FromBody] CreateWorkoutPlanRequest request)
        {
            var userId = GetUserId();
            var result = await _workoutPlanService.CreateWorkoutPlanAsync(userId, request);
            return CreatedAtAction(nameof(GetWorkoutPlanById), new { id = result.Id }, result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetWorkoutPlanById(int id)
        {
            var userId = GetUserId();
            var result = await _workoutPlanService.GetWorkoutPlanByIdAsync(userId, id);
            return Ok(result);
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchPublicWorkoutPlans([FromQuery] string searchTerm, [FromQuery] string category, [FromQuery] Guid? authorId, [FromQuery] int? dayOfWeek, [FromQuery] bool sortByDifficultyDesc = false, [FromQuery] int skip = 0, [FromQuery] int take = 10)
        {
            Guid userId = User.Identity?.IsAuthenticated == true ? GetUserId() : Guid.Empty;
            var result = await _workoutPlanService.SearchPublicWorkoutPlansAsync(userId, searchTerm, category, authorId, dayOfWeek, sortByDifficultyDesc, skip, take);
            return Ok(result);
        }

        [HttpGet("me/favorites")]
        public async Task<IActionResult> GetUserFavoritePlans()
        {
            var userId = GetUserId();
            var result = await _workoutPlanService.GetUserFavoritePlansAsync(userId);
            return Ok(result);
        }

        [HttpGet("me/authored")]
        public async Task<IActionResult> GetUserAuthoredPlans()
        {
            var userId = GetUserId();
            var result = await _workoutPlanService.GetUserAuthoredPlansAsync(userId);
            return Ok(result);
        }

        [HttpGet("me/current")]
        public async Task<IActionResult> GetUserCurrentPlan()
        {
            var userId = GetUserId();
            var result = await _workoutPlanService.GetUserCurrentPlanAsync(userId);
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateWorkoutPlan(int id, [FromBody] UpdateWorkoutPlanRequest request)
        {
            var userId = GetUserId();
            var result = await _workoutPlanService.UpdateWorkoutPlanAsync(userId, id, request);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWorkoutPlan(int id)
        {
            var userId = GetUserId();
            await _workoutPlanService.DeleteWorkoutPlanAsync(userId, id);
            return NoContent();
        }

        [HttpPost("{id}/days")]
        public async Task<IActionResult> AddWorkoutDay(int id, [FromBody] AddWorkoutDayRequest request)
        {
            var userId = GetUserId();
            var result = await _workoutPlanService.AddWorkoutDayAsync(userId, id, request);
            return Ok(result);
        }

        [HttpPut("{id}/days/{dayId}")]
        public async Task<IActionResult> UpdateWorkoutDay(int id, int dayId, [FromBody] UpdateWorkoutDayRequest request)
        {
            var userId = GetUserId();
            var result = await _workoutPlanService.UpdateWorkoutDayAsync(userId, id, dayId, request);
            return Ok(result);
        }

        [HttpDelete("{id}/days/{dayId}")]
        public async Task<IActionResult> DeleteWorkoutDay(int id, int dayId)
        {
            var userId = GetUserId();
            await _workoutPlanService.DeleteWorkoutDayAsync(userId, id, dayId);
            return NoContent();
        }

        [HttpPost("{id}/days/{dayId}/exercises")]
        public async Task<IActionResult> AddExerciseToDay(int id, int dayId, [FromBody] AddExerciseToDayRequest request)
        {
            var userId = GetUserId();
            var result = await _workoutPlanService.AddExerciseToDayAsync(userId, id, dayId, request);
            return Ok(result);
        }

        [HttpPut("{id}/days/{dayId}/exercises/{exerciseId}")]
        public async Task<IActionResult> UpdateExerciseInDay(int id, int dayId, int exerciseId, [FromBody] UpdateExerciseInDayRequest request)
        {
            var userId = GetUserId();
            var result = await _workoutPlanService.UpdateExerciseInDayAsync(userId, id, dayId, exerciseId, request);
            return Ok(result);
        }

        [HttpDelete("{id}/days/{dayId}/exercises/{exerciseId}")]
        public async Task<IActionResult> DeleteExerciseFromDay(int id, int dayId, int exerciseId)
        {
            var userId = GetUserId();
            await _workoutPlanService.DeleteExerciseFromDayAsync(userId, id, dayId, exerciseId);
            return NoContent();
        }

        [HttpPost("{id}/favorite")]
        public async Task<IActionResult> AddPlanToFavorites(int id)
        {
            var userId = GetUserId();
            await _workoutPlanService.AddPlanToFavoritesAsync(userId, id);
            return NoContent();
        }

        [HttpDelete("{id}/favorite")]
        public async Task<IActionResult> RemovePlanFromFavorites(int id)
        {
            var userId = GetUserId();
            await _workoutPlanService.RemovePlanFromFavoritesAsync(userId, id);
            return NoContent();
        }

        [HttpPost("{id}/current")]
        public async Task<IActionResult> SetUserCurrentPlan(int id)
        {
            var userId = GetUserId();
            await _workoutPlanService.SetUserCurrentPlanAsync(userId, id);
            return NoContent();
        }

        [HttpDelete("me/current")]
        public async Task<IActionResult> UnsetUserCurrentPlan()
        {
            var userId = GetUserId();
            await _workoutPlanService.UnsetUserCurrentPlanAsync(userId);
            return NoContent();
        }
    }
}
