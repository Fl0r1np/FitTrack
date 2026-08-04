using FitTrack.Business.DTOs.Requests;
using FitTrack.Business.DTOs.Responses;
using FitTrack.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.SemanticKernel;
using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace FitTrack.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [EnableRateLimiting("ChatPolicy")]
    public class ChatController : ControllerBase
    {
        private readonly IChatbotService _chatbotService;

        public ChatController(IChatbotService chatbotService)
        {
            _chatbotService = chatbotService;
        }

        [HttpPost("message")]
        public async Task<IActionResult> Message([FromBody] ChatRequest request, CancellationToken cancellationToken)
        {
            // Security Review requirement: ensure we use the UserId from the token to prevent IDOR.
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out var userId))
            {
                return Unauthorized(new { message = "Invalid user token." });
            }

            try
            {
                var response = await _chatbotService.GetChatResponseAsync(userId, request, cancellationToken);
                return Ok(response);
            }
            catch (HttpOperationException ex) when (ex.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
            {
                return StatusCode(429, new { message = "You have exceeded the maximum number of prompts per minute. Please wait a moment and try again." });
            }
            catch (HttpOperationException)
            {
                return StatusCode(502, new { message = "The AI service is currently unavailable or returned an error." });
            }
            catch (TaskCanceledException)
            {
                // 499 Client Closed Request
                return StatusCode(499, new { message = "Request was canceled by the client." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An unexpected error occurred while processing the chat request." });
            }
        }
    }
}
