using FitTrack.Business.DTOs.Requests;
using FitTrack.Business.DTOs.Responses;
using FitTrack.DataAccess.Repositories.Interfaces;
using FitTrack.Domain.Entities;
using FitTrack.Domain.Enums;
using FitTrack.Services.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FitTrack.Services.Implementations
{
    public class UserGoalService : IUserGoalService
    {
        private readonly ILogger<UserGoalService> _logger;
        private readonly IUserGoalRepository _repository;
        private readonly IUserWeightRepository _weightRepository;

        public UserGoalService(ILogger<UserGoalService> logger, IUserGoalRepository repository, IUserWeightRepository weightRepository)
        {
            _logger = logger;
            _repository = repository;
            _weightRepository = weightRepository;
        }

        private UserGoalResponse MapToResponse(UserGoal goal)
        {
            if (goal == null)
            {
                return null;
            }
            return new UserGoalResponse
            {
                Id = goal.Id,
                UserId = goal.UserId,
                GoalType = goal.GoalType,
                TargetWeightKg = goal.TargetWeightKg,
                TargetDate = goal.TargetDate,
                SetAt = goal.SetAt,
                Status = goal.Status,
                AchievedAt = goal.AchievedAt,
                Notes = goal.Notes
            };
        }

        public async Task<UserGoalResponse> CreateGoalAsync(Guid userId, CreateUserGoalRequest request)
        {
            _logger.LogInformation("Attempting to create a new user goal for user {UserId}", userId);

            var activeGoal = await _repository.GetActiveGoalAsync(userId);
            if (activeGoal != null)
            {
                throw new InvalidOperationException("User already has an active goal.");
            }

            var goal = new UserGoal
            {
                UserId = userId,
                GoalType = request.GoalType,
                TargetWeightKg = request.TargetWeightKg,
                TargetDate = request.TargetDate,
                SetAt = DateTime.UtcNow,
                Status = UserGoalStatus.Active
            };

            var createdGoal = await _repository.AddGoalAsync(goal);
            var response = MapToResponse(createdGoal);

            _logger.LogInformation("User goal created successfully for user {UserId}", userId);
            return response;
        }

        public async Task<UserGoalResponse> GetActiveGoalAsync(Guid userId)
        {
            _logger.LogInformation("Attempting to retrieve the active goal for user {UserId}", userId);

            var activeGoal = await _repository.GetActiveGoalAsync(userId);
            var response = MapToResponse(activeGoal);

            _logger.LogInformation("Active goal retrieved successfully for user {UserId}", userId);
            return response;
        }

        public async Task<List<UserGoalResponse>> GetCompletedGoalsAsync(Guid userId, int skip, int take)
        {
            _logger.LogInformation("Attempting to retrieve completed goals for user {UserId}", userId);

            var goals = await _repository.GetGoalsByStatusAsync(userId, UserGoalStatus.Achieved, skip, take);
            var response = goals.Select(MapToResponse).ToList();

            _logger.LogInformation("Completed goals retrieved successfully for user {UserId}", userId);
            return response;
        }

        public async Task<UserGoalResponse> AchieveGoalAsync(Guid userId, int goalId, UpdateUserGoalStatusRequest request)
        {
            _logger.LogInformation("Attempting to achieve goal {GoalId} for user {UserId}", goalId, userId);

            var goal = await _repository.GetGoalByIdAsync(goalId, userId);
            if (goal == null)
            {
                throw new KeyNotFoundException("Goal not found.");
            }
            if (goal.Status != UserGoalStatus.Active)
            {
                throw new InvalidOperationException("Only active goals can be achieved.");
            }

            goal.Status = UserGoalStatus.Achieved;
            goal.AchievedAt = DateTime.UtcNow;
            goal.Notes = request.Notes;

            // Note: The Target Weight is used as the Achieved Weight
            var updatedGoal = await _repository.UpdateGoalAsync(goal);
            var response = MapToResponse(updatedGoal);

            _logger.LogInformation("Goal marked as achieved for user {UserId}", userId);

            return response;
        }

        public async Task<UserGoalResponse> AbandonGoalAsync(Guid userId, int goalId)
        {
            _logger.LogInformation("Attempting to abandon goal {GoalId} for user {UserId}", goalId, userId);

            var goal = await _repository.GetGoalByIdAsync(goalId, userId);
            if (goal == null)
            {
                throw new KeyNotFoundException("Goal not found.");
            }

            if (goal.Status != UserGoalStatus.Active)
            {
                throw new InvalidOperationException("Only active goals can be abandoned.");
            }

            goal.Status = UserGoalStatus.Abandoned;
            var updatedGoal = await _repository.UpdateGoalAsync(goal);
            var response = MapToResponse(updatedGoal);

            _logger.LogInformation("Goal marked as abandoned for user {UserId}", userId);
            return response;
        }

        public async Task<UserGoalStatsResponse> GetGoalStatsAsync(Guid userId)
        {
            _logger.LogInformation("Attempting to retrieve goal statistics for user {UserId}", userId);

            var goals = await _repository.GetAllGoalsAsync(userId);
            var stats = new UserGoalStatsResponse();
            stats.TotalGoals = goals.Count;

            if (stats.TotalGoals == 0)
            {
                return stats;
            }

            stats.AchievedBeforeTarget = goals.Count(g => g.Status == UserGoalStatus.Achieved && g.AchievedAt <= g.TargetDate);
            stats.AchievedAfterTarget = goals.Count(g => g.Status == UserGoalStatus.Achieved && g.AchievedAt > g.TargetDate);
            stats.InProgress = goals.Count(g => g.Status == UserGoalStatus.Active);

            var achievedCount = goals.Count(g => g.Status == UserGoalStatus.Achieved);
            stats.OnTimeCompletionRate = achievedCount > 0
                ? (float)stats.AchievedBeforeTarget / achievedCount * 100f
                : 0f;

            stats.GoalTypeBreakdown = goals.GroupBy(g => g.GoalType.ToString())
                                           .ToDictionary(g => g.Key, g => g.Count());

            stats.EstimatedCompletionProgress = 0f; // Mocked until UserBodyWeight feature is fully linked with historical sets.

            _logger.LogInformation("Goal statistics retrieved successfully for user {UserId}", userId);
            return stats;
        }
    }
}
