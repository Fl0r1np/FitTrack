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
    public class CalorieService : ICalorieService
    {
        private readonly IUserCalorieLogRepository _calorieRepository;
        private readonly IUserGoalRepository _goalRepository;
        private readonly IUserRepository _userRepository;
        private readonly IUserWeightRepository _weightRepository;
        private readonly ILogger<CalorieService> _logger;

        public CalorieService(
            IUserCalorieLogRepository calorieRepository,
            IUserGoalRepository goalRepository,
            IUserRepository userRepository,
            IUserWeightRepository weightRepository,
            ILogger<CalorieService> logger)
        {
            _calorieRepository = calorieRepository;
            _goalRepository = goalRepository;
            _userRepository = userRepository;
            _weightRepository = weightRepository;
            _logger = logger;
        }

        public async Task<DailyCalorieSummaryResponse> AddCalorieLogAsync(Guid userId, AddCalorieLogRequest request)
        {
            _logger.LogInformation("Attempting to add calorie log for user {UserId}", userId);

            // Validate active goal exists
            var activeGoal = await _goalRepository.GetActiveGoalAsync(userId);
            if (activeGoal == null)
            {
                throw new InvalidOperationException("User does not have an active goal.");
            }

            var log = new UserCalorieLog
            {
                UserId = userId,
                CaloriesKcal = request.CaloriesKcal,
                LoggedAt = DateTime.UtcNow,
                Notes = request.Notes
            };

            await _calorieRepository.AddLogAsync(log);

            var result = await GetTodaySummaryAsync(userId);

            _logger.LogInformation("Successfully added calorie log for user {UserId}. Total calories today: {TotalCalories}", userId, result.TotalCaloriesConsumed);
            return result;
        }

        public async Task<DailyCalorieSummaryResponse> GetTodaySummaryAsync(Guid userId)
        {
            _logger.LogInformation("Attempting to fetch today's calorie summary for user {UserId}", userId);
            var result = await GetSummaryForDateAsync(userId, DateTime.UtcNow);
            _logger.LogInformation("Successfully fetched today's calorie summary for user {UserId}. Total calories: {TotalCalories}", userId, result.TotalCaloriesConsumed);
            return result;
        }

        public async Task<List<DailyCalorieSummaryResponse>> GetSummariesAsync(Guid userId, int days)
        {
            _logger.LogInformation("Attempting to fetch calorie summaries for the past {Days} days for user {UserId}", days, userId);
            var activeGoal = await _goalRepository.GetActiveGoalAsync(userId);
            if (activeGoal == null)
            {
                throw new InvalidOperationException("User does not have an active goal.");
            }

            var target = await CalculateDailyTargetAsync(userId, activeGoal);

            var endDate = DateTime.UtcNow;
            var startDate = endDate.AddDays(-days + 1);

            var logs = await _calorieRepository.GetLogsByDateRangeAsync(userId, startDate, endDate);

            var summaries = new List<DailyCalorieSummaryResponse>();

            for (int i = 0; i < days; i++)
            {
                var currentDate = startDate.AddDays(i);
                var logsForDay = logs.Where(l => l.LoggedAt.Date == currentDate.Date).ToList();

                var totalCalories = logsForDay.Sum(l => l.CaloriesKcal);
                var percentage = target > 0 ? (totalCalories / target) * 100 : 0;

                summaries.Add(new DailyCalorieSummaryResponse
                {
                    Date = DateOnly.FromDateTime(currentDate),
                    TotalCaloriesConsumed = totalCalories,
                    DailyTarget = target,
                    HasEntries = logsForDay.Any(),
                    PercentageOfTarget = percentage,
                    FeedbackMessage = GenerateFeedbackMessage(percentage, activeGoal.GoalType, logsForDay.Any())
                });
            }

            var result = summaries.OrderBy(s => s.Date).ToList();
            _logger.LogInformation("Successfully fetched calorie summaries for the past {Days} days for user {UserId}", days, userId);
            return result;
        }

        private async Task<DailyCalorieSummaryResponse> GetSummaryForDateAsync(Guid userId, DateTime date)
        {
            _logger.LogInformation("Attempting to fetch calorie summary for {Date} for user {UserId}", date.ToShortDateString(), userId);
            var activeGoal = await _goalRepository.GetActiveGoalAsync(userId);
            if (activeGoal == null)
            {
                throw new InvalidOperationException("User does not have an active goal.");
            }

            var target = await CalculateDailyTargetAsync(userId, activeGoal);
            var logs = await _calorieRepository.GetLogsByDateAsync(userId, date);

            var totalCalories = logs.Sum(l => l.CaloriesKcal);
            var percentage = target > 0 ? (totalCalories / target) * 100 : 0;

            var result = new DailyCalorieSummaryResponse
            {
                Date = DateOnly.FromDateTime(date),
                TotalCaloriesConsumed = totalCalories,
                DailyTarget = target,
                HasEntries = logs.Any(),
                PercentageOfTarget = percentage,
                FeedbackMessage = GenerateFeedbackMessage(percentage, activeGoal.GoalType, logs.Any())
            };
            _logger.LogInformation("Successfully fetched calorie summary for {Date} for user {UserId}. Total calories: {TotalCalories}", date.ToShortDateString(), userId, totalCalories);
            return result;
        }

        private async Task<float> CalculateDailyTargetAsync(Guid userId, UserGoal activeGoal)
        {
            var user = await _userRepository.GetUserByIdAsync(userId);
            if (user == null)
            {
                throw new KeyNotFoundException("User not found.");
            }

            if (user.HeightCm <= 0)
            {
                throw new InvalidOperationException("User height is missing. Please update your profile.");
            }

            // Get latest weight, fallback to User.WeightKg
            var latestWeightRecord = await _weightRepository.GetLastWeightRecordAsync(userId);
            var latestWeight = latestWeightRecord?.WeightKg ?? user.WeightKg;

            if (latestWeight <= 0)
            {
                throw new InvalidOperationException("User weight is missing. Please update your profile or add a weight log.");
            }

            int age = DateTime.UtcNow.Year - user.BirthDay.Year;
            if (user.BirthDay.Date > DateTime.UtcNow.AddYears(-age)) age--;

            float bmr;
            if (user.Gender == Gender.Male)
            {
                bmr = (10 * latestWeight) + (6.25f * user.HeightCm) - (5 * age) + 5;
            }
            else
            {
                bmr = (10 * latestWeight) + (6.25f * user.HeightCm) - (5 * age) - 161;
            }

            float activityMultiplier = user.FitnessLevel switch
            {
                FitnessLevel.Beginner => 1.2f,
                FitnessLevel.Novice => 1.35f,
                FitnessLevel.Intermediate => 1.55f,
                FitnessLevel.Advanced => 1.6f,
                FitnessLevel.Expert => 1.725f,
                _ => 1.2f
            };

            float tdee = bmr * activityMultiplier;

            float adjustedTarget = activeGoal.GoalType switch
            {
                UserGoalType.WeightLoss => tdee - 500,
                UserGoalType.MuscleGain => tdee + 300,
                UserGoalType.Endurance => tdee,
                _ => tdee
            };

            return (float)Math.Round(adjustedTarget);
        }

        private string GenerateFeedbackMessage(float percentage, UserGoalType goalType, bool hasEntries)
        {
            if (!hasEntries)
            {
                return "No calories logged today.";
            }
            if (percentage < 80)
            {
                return goalType == UserGoalType.WeightLoss
                    ? "Great deficit! But make sure you're fueling properly."
                    : "You're significantly under your calorie goal — make sure you're fueling properly!";
            }
            if (percentage >= 80 && percentage < 95)
            {
                return "Almost there! You're slightly under your daily target.";
            }
            if (percentage >= 95 && percentage <= 105)
            {
                return "Perfect! You hit your calorie goal today.";
            }
            if (percentage > 105 && percentage <= 120)
            {
                return goalType == UserGoalType.MuscleGain
                    ? "Good job! Slightly over, which is fine for muscle gain."
                    : "You exceeded your calorie goal slightly today.";
            }

            return "You exceeded your calorie goal by quite a bit today.";
        }
    }
}
