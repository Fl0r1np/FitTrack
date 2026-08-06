using FitTrack.Business.DTOs.Requests;
using FitTrack.Business.DTOs.Responses;
using FitTrack.DataAccess.Repositories.Interfaces;
using FitTrack.Domain.Enums;
using FitTrack.Services.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.Google;
using System;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace FitTrack.Services.Implementations
{
    public class ChatbotService : IChatbotService
    {
        private readonly ILogger<ChatbotService> _logger;
        private readonly Kernel _kernel;
        private readonly IChatCompletionService _chatCompletionService;
        private readonly IUserRepository _userRepository;
        private readonly IWorkoutPlanRepository _workoutPlanRepository;
        private readonly IUserGoalRepository _userGoalRepository;
        private readonly IUserWeightRepository _userWeightRepository;

        public ChatbotService(
            ILogger<ChatbotService> logger,
            Kernel kernel,
            IChatCompletionService chatCompletionService,
            IUserRepository userRepository,
            IWorkoutPlanRepository workoutPlanRepository,
            IUserGoalRepository userGoalRepository,
            IUserWeightRepository userWeightRepository)
        {
            _logger = logger;
            _kernel = kernel;
            _chatCompletionService = chatCompletionService;
            _userRepository = userRepository;
            _workoutPlanRepository = workoutPlanRepository;
            _userGoalRepository = userGoalRepository;
            _userWeightRepository = userWeightRepository;
        }

        public async Task<ChatResponseDto> GetChatResponseAsync(Guid userId, ChatRequest request, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation("Processing chat request for user {UserId}", userId);

            // Gather context
            var user = await _userRepository.GetUserByIdAsync(userId);
            var activePlan = await _workoutPlanRepository.GetUserCurrentPlanAsync(userId);
            var activeGoal = await _userGoalRepository.GetActiveGoalAsync(userId);
            var lastWeight = await _userWeightRepository.GetLastWeightRecordAsync(userId);

            var systemPrompt = BuildSystemPrompt(user, activePlan, activeGoal, lastWeight);

            var history = new ChatHistory(systemPrompt);

            // Add sliding window history
            foreach (var msg in request.History)
            {
                if (msg.Role == ChatMessageSenderRole.User)
                    history.AddUserMessage(msg.Content);
                else if (msg.Role == ChatMessageSenderRole.Assistant)
                    history.AddAssistantMessage(msg.Content);
            }

            // Add the new prompt
            history.AddUserMessage(request.Prompt);

            // Execution settings to force JSON output and auto-invoke functions
            var executionSettings = new GeminiPromptExecutionSettings
            {
                ToolCallBehavior = GeminiToolCallBehavior.AutoInvokeKernelFunctions
            };

            var responseMessage = await _chatCompletionService.GetChatMessageContentAsync(
                history,
                executionSettings,
                _kernel,
                cancellationToken);

            var responseContent = responseMessage.Content ?? "{}";

            // Strip markdown code block if Gemini wrapped the JSON
            responseContent = responseContent.Trim();
            if (responseContent.StartsWith("```json", StringComparison.OrdinalIgnoreCase))
            {
                responseContent = responseContent.Substring(7);
                if (responseContent.EndsWith("```"))
                {
                    responseContent = responseContent.Substring(0, responseContent.Length - 3);
                }
            }
            else if (responseContent.StartsWith("```", StringComparison.OrdinalIgnoreCase))
            {
                responseContent = responseContent.Substring(3);
                if (responseContent.EndsWith("```"))
                {
                    responseContent = responseContent.Substring(0, responseContent.Length - 3);
                }
            }
            responseContent = responseContent.Trim();

            // Try parse JSON to extract the Message or just return RawJson
            string message = "I'm sorry, I couldn't process that.";
            try
            {
                using var jsonDoc = JsonDocument.Parse(responseContent);
                if (jsonDoc.RootElement.TryGetProperty("message", out var messageProp))
                {
                    message = messageProp.GetString() ?? "";
                }
                else
                {
                    message = "Here is your workout information.";
                }
            }
            catch
            {
                // Fallback if not valid JSON
                message = responseContent;
            }

            return new ChatResponseDto
            {
                Message = message,
                RawJson = responseContent
            };
        }

        private string BuildSystemPrompt(Domain.Entities.User user, Domain.Entities.WorkoutPlan plan, Domain.Entities.UserGoal goal, Domain.Entities.UserBodyWeight weight)
        {
            var planInfo = plan != null ? $"Active Plan: {plan.Name} (ID: {plan.Id})" : "Active Plan: None";
            var goalInfo = goal != null ? $"Current Goal: {goal.GoalType} - Target: {goal.TargetWeightKg} kg" : "Current Goal: None";
            var weightInfo = weight != null ? $"Current Weight: {weight.WeightKg} kg" : "Current Weight: Unknown";
            var dateInfo = $"Today is {DateTime.UtcNow.DayOfWeek}, {DateTime.UtcNow:yyyy-MM-dd}.";

            var template = FitTrack.Services.Templates.SystemPromptTemplate.Template;

            var prompt = template
                .Replace("{FullName}", user.FullName)
                .Replace("{PlanInfo}", planInfo)
                .Replace("{GoalInfo}", goalInfo)
                .Replace("{WeightInfo}", weightInfo)
                .Replace("{DateInfo}", dateInfo);

            return prompt;
        }
    }
}
