using FitTrack.Business.DTOs.Responses;
using FitTrack.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FitTrack.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ExercisesController : ControllerBase
    {
        private readonly IExerciseService _exerciseService;

        public ExercisesController(IExerciseService exerciseService)
        {
            _exerciseService = exerciseService;
        }

        /// <summary>
        /// Gets all public exercises available to be added to workout plans.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ExerciseResponse>>> GetPublicExercises()
        {
            var result = await _exerciseService.GetPublicExercisesAsync();
            return Ok(result);
        }
    }
}
