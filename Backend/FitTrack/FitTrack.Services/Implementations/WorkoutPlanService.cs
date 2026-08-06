using FitTrack.Business.DTOs.Requests;
using FitTrack.Business.DTOs.Responses;
using FitTrack.Common.Exceptions;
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
    public class WorkoutPlanService : IWorkoutPlanService
    {
        private readonly ILogger<WorkoutPlanService> _logger;
        private readonly IWorkoutPlanRepository _planRepo;
        private readonly IExerciseRepository _exerciseRepo;

        public WorkoutPlanService(
            ILogger<WorkoutPlanService> logger,
            IWorkoutPlanRepository planRepo,
            IExerciseRepository exerciseRepo)
        {
            _logger = logger;
            _planRepo = planRepo;
            _exerciseRepo = exerciseRepo;
        }

        #region Mappers
        private WorkoutPlanResponse MapToResponse(WorkoutPlan plan)
        {
            if (plan == null) return null;
            return new WorkoutPlanResponse
            {
                Id = plan.Id,
                Name = plan.Name,
                Description = plan.Description,
                AuthorId = plan.AuthorId,
                Category = plan.Category,
                DifficultyLevel = plan.DifficultyLevel,
                IsPublic = plan.IsPublic
            };
        }

        private WorkoutPlanDetailResponse MapToDetailResponse(WorkoutPlan plan)
        {
            if (plan == null) return null;
            return new WorkoutPlanDetailResponse
            {
                Id = plan.Id,
                Name = plan.Name,
                Description = plan.Description,
                AuthorId = plan.AuthorId,
                Category = plan.Category,
                DifficultyLevel = plan.DifficultyLevel,
                IsPublic = plan.IsPublic,
                WorkoutDays = plan.WorkoutDays?.Select(d => new WorkoutDayResponse
                {
                    Id = d.Id,
                    WorkoutPlanId = d.WorkoutPlanId,
                    Name = d.Name,
                    DayOfWeek = d.DayOfWeek,
                    Exercises = d.WorkoutExercises?.Select(e => new WorkoutDayExerciseResponse
                    {
                        Id = e.Id,
                        WorkoutDayId = e.WorkoutDayId,
                        ExerciseId = e.ExerciseId,
                        Sets = e.Sets,
                        SetOrder = e.SetOrder,
                        Reps = e.Reps,
                        Exercise = e.Exercise != null ? new ExerciseResponse
                        {
                            Id = e.Exercise.Id,
                            Name = e.Exercise.Name,
                            Description = e.Exercise.Description,
                            TargetMuscleGroup = e.Exercise.TargetMuscleGroup,
                            DifficultyLevel = e.Exercise.DifficultyLevel,
                            ImageUrl = e.Exercise.ImageUrl,
                            VideoUrl = e.Exercise.VideoUrl
                        } : null
                    }).ToList() ?? new List<WorkoutDayExerciseResponse>()
                }).ToList() ?? new List<WorkoutDayResponse>()
            };
        }

        private WorkoutDayResponse MapToDayResponse(WorkoutDay d)
        {
            if (d == null) return null;
            return new WorkoutDayResponse
            {
                Id = d.Id,
                WorkoutPlanId = d.WorkoutPlanId,
                Name = d.Name,
                DayOfWeek = d.DayOfWeek,
                Exercises = d.WorkoutExercises?.Select(e => new WorkoutDayExerciseResponse
                {
                    Id = e.Id,
                    WorkoutDayId = e.WorkoutDayId,
                    ExerciseId = e.ExerciseId,
                    Sets = e.Sets,
                    SetOrder = e.SetOrder,
                    Reps = e.Reps
                }).ToList() ?? new List<WorkoutDayExerciseResponse>()
            };
        }
        #endregion

        public async Task<WorkoutPlanDetailResponse> CreateWorkoutPlanAsync(Guid authorId, CreateWorkoutPlanRequest request)
        {
            _logger.LogInformation("Attempting to create a new workout plan.");

            var plan = new WorkoutPlan
            {
                AuthorId = authorId,
                Name = request.Name,
                Description = request.Description,
                Category = request.Category,
                DifficultyLevel = request.DifficultyLevel,
                IsPublic = request.IsPublic
            };

            var createdPlan = await _planRepo.CreateWorkoutPlanAsync(plan);
            var result = MapToDetailResponse(createdPlan);

            _logger.LogInformation("Workout plan created successfully with ID: {PlanId}", result.Id);
            return result;

        }

        public async Task<WorkoutPlanDetailResponse> GetWorkoutPlanByIdAsync(Guid userId, int id)
        {
            _logger.LogInformation("Attempting to get get the workout plan with the id {id}", id);

            var plan = await _planRepo.GetWorkoutPlanByIdAsync(id);
            if (plan == null)
            {
                throw new NotFoundException($"WorkoutPlan with id {id} not found.");
            }
            // Data Privacy: Only author can view private plans
            if (!plan.IsPublic && plan.AuthorId != userId)
            {
                throw new ForbiddenException("You do not have access to this private workout plan.");
            }

            var result = MapToDetailResponse(plan);

            _logger.LogInformation("Successfully retrieved the workout plan with the id {id}", id);
            return result;

        }

        public async Task<List<WorkoutPlanResponse>> SearchPublicWorkoutPlansAsync(
            Guid userId,
            string? searchTerm,
            string? category,
            Guid? authorId,
            int? dayOfWeek,
            bool sortByDifficultyDesc,
            int skip,
            int take
            )
        {
            _logger.LogInformation("Attempting to search for public workout plans.");

            WorkoutCategory? enumCategory = null;
            if (!string.IsNullOrEmpty(category) && Enum.TryParse<WorkoutCategory>(category, true, out var parsedCategory))
            {
                enumCategory = parsedCategory;
            }

            var plans = await _planRepo.SearchPublicWorkoutPlansAsync(searchTerm, enumCategory, authorId, dayOfWeek, sortByDifficultyDesc, skip, take, userId);
            var result = plans.Select(MapToResponse).ToList();

            _logger.LogInformation("Successfully retrieved {Count} public workout plans.", result.Count);
            return result;
        }

        public async Task<List<WorkoutPlanResponse>> GetUserFavoritePlansAsync(Guid userId)
        {
            _logger.LogInformation("Attempting to get favorite workout plans for user {UserId}.", userId);

            var plans = await _planRepo.GetUserFavoritePlansAsync(userId);
            var result = plans.Select(MapToResponse).ToList();

            _logger.LogInformation("Successfully retrieved {Count} favorite workout plans for user {UserId}.", result.Count, userId);
            return result;
        }

        public async Task<List<WorkoutPlanResponse>> GetUserAuthoredPlansAsync(Guid userId)
        {
            _logger.LogInformation("Attempting to get authored workout plans for user {UserId}.", userId);

            var plans = await _planRepo.GetUserAuthoredPlansAsync(userId);
            var result = plans.Select(MapToResponse).ToList();

            _logger.LogInformation("Successfully retrieved {Count} authored workout plans for user {UserId}.", result.Count, userId);
            return result;
        }

        public async Task<WorkoutPlanDetailResponse> GetUserCurrentPlanAsync(Guid userId)
        {
            _logger.LogInformation("Attempting to get current workout plan for user {UserId}.", userId);

            var plan = await _planRepo.GetUserCurrentPlanAsync(userId);
            var result = MapToDetailResponse(plan);

            _logger.LogInformation("Successfully retrieved current workout plan for user {UserId}.", userId);
            return result;
        }

        private async Task<WorkoutPlan> EnsureOwnershipAsync(Guid userId, int planId)
        {
            _logger.LogInformation("Ensuring ownership for user {UserId} on workout plan {PlanId}.", userId, planId);

            var plan = await _planRepo.GetWorkoutPlanByIdAsync(planId);
            if (plan == null)
            {
                throw new NotFoundException($"WorkoutPlan with id {planId} not found.");
            }
            if (plan.AuthorId != userId)
            {
                throw new ForbiddenException("You do not have permission to modify this workout plan.");
            }
            _logger.LogInformation("Ownership confirmed for user {UserId} on workout plan {PlanId}.", userId, planId);
            return plan;
        }

        public async Task<WorkoutPlanDetailResponse> UpdateWorkoutPlanAsync(Guid userId, int id, UpdateWorkoutPlanRequest request)
        {
            _logger.LogInformation("Attempting to update workout plan with id {PlanId} for user {UserId}.", id, userId);

            var plan = await EnsureOwnershipAsync(userId, id);

            plan.Name = request.Name;
            plan.Description = request.Description;
            plan.Category = request.Category;
            plan.DifficultyLevel = request.DifficultyLevel;
            plan.IsPublic = request.IsPublic;

            var updated = await _planRepo.UpdateWorkoutPlanAsync(plan);
            var result = MapToDetailResponse(updated);

            _logger.LogInformation("Successfully updated workout plan with id {PlanId} for user {UserId}.", id, userId);
            return result;

        }

        public async Task DeleteWorkoutPlanAsync(Guid userId, int id)
        {
            _logger.LogInformation("Attempting to delete workout plan with id {PlanId} for user {UserId}.", id, userId);

            await EnsureOwnershipAsync(userId, id);
            await _planRepo.DeleteWorkoutPlanAsync(id);

            _logger.LogInformation("Successfully deleted workout plan with id {PlanId} for user {UserId}.", id, userId);
        }

        public async Task<WorkoutDayResponse> AddWorkoutDayAsync(Guid userId, int workoutPlanId, AddWorkoutDayRequest request)
        {
            _logger.LogInformation("Attempting to add a new workout day to plan {PlanId} for user {UserId}.", workoutPlanId, userId);

            await EnsureOwnershipAsync(userId, workoutPlanId);
            var day = new WorkoutDay
            {
                WorkoutPlanId = workoutPlanId,
                Name = request.Name,
                DayOfWeek = request.DayOfWeek
            };
            await _planRepo.AddWorkoutDayAsync(day);
            var result = MapToDayResponse(day);

            _logger.LogInformation("Successfully added a new workout day with id {DayId} to plan {PlanId} for user {UserId}.", result.Id, workoutPlanId, userId);
            return result;

        }

        public async Task<WorkoutDayResponse> UpdateWorkoutDayAsync(Guid userId, int workoutPlanId, int dayId, UpdateWorkoutDayRequest request)
        {
            _logger.LogInformation("Attempting to update workout day with id {DayId} in plan {PlanId} for user {UserId}.", dayId, workoutPlanId, userId);

            var plan = await EnsureOwnershipAsync(userId, workoutPlanId);
            var day = plan.WorkoutDays.FirstOrDefault(d => d.Id == dayId);
            if (day == null)
            {
                throw new NotFoundException($"WorkoutDay with id {dayId} not found in this plan.");
            }

            day.Name = request.Name;
            day.DayOfWeek = request.DayOfWeek;

            await _planRepo.UpdateWorkoutDayAsync(day);
            var result =  MapToDayResponse(day);

            _logger.LogInformation("Successfully updated workout day with id {DayId} in plan {PlanId} for user {UserId}.", dayId, workoutPlanId, userId);
            return result;
        }

        public async Task DeleteWorkoutDayAsync(Guid userId, int workoutPlanId, int dayId)
        {
            _logger.LogInformation("Attempting to delete workout day with id {DayId} from plan {PlanId} for user {UserId}.", dayId, workoutPlanId, userId);

            var plan = await EnsureOwnershipAsync(userId, workoutPlanId);
            if (!plan.WorkoutDays.Any(d => d.Id == dayId))
            {
                throw new NotFoundException($"WorkoutDay with id {dayId} not found in this plan.");
            }

            await _planRepo.DeleteWorkoutDayAsync(dayId);

            _logger.LogInformation("Successfully deleted workout day with id {DayId} from plan {PlanId} for user {UserId}.", dayId, workoutPlanId, userId);
        }

        public async Task<WorkoutDayExerciseResponse> AddExerciseToDayAsync(Guid userId, int workoutPlanId, int dayId, AddExerciseToDayRequest request)
        {
            _logger.LogInformation("Attempting to add exercise with id {ExerciseId} to workout day {DayId} in plan {PlanId} for user {UserId}.", request.ExerciseId, dayId, workoutPlanId, userId);
            var plan = await EnsureOwnershipAsync(userId, workoutPlanId);
            if (!plan.WorkoutDays.Any(d => d.Id == dayId))
            {
                throw new NotFoundException($"WorkoutDay with id {dayId} not found.");
            }

            var exercise = await _exerciseRepo.GetExerciseByIdAsync(request.ExerciseId);
            if (exercise == null)
            {
                throw new NotFoundException($"Exercise with id {request.ExerciseId} not found.");
            }
            var workoutDayExercise = new WorkoutDayExercise
            {
                WorkoutDayId = dayId,
                ExerciseId = request.ExerciseId,
                Sets = request.Sets,
                SetOrder = request.SetOrder,
                Reps = request.Reps
            };

            await _planRepo.AddExerciseToDayAsync(workoutDayExercise);

            var result = new WorkoutDayExerciseResponse
            {
                Id = workoutDayExercise.Id,
                WorkoutDayId = workoutDayExercise.WorkoutDayId,
                ExerciseId = workoutDayExercise.ExerciseId,
                Sets = workoutDayExercise.Sets,
                SetOrder = workoutDayExercise.SetOrder,
                Reps = workoutDayExercise.Reps
            };

            _logger.LogInformation("Successfully added exercise with id {ExerciseId} to workout day {DayId} in plan {PlanId} for user {UserId}.", request.ExerciseId, dayId, workoutPlanId, userId);
            return result;

        }

        public async Task<WorkoutDayExerciseResponse> UpdateExerciseInDayAsync(Guid userId, int workoutPlanId, int dayId, int exerciseId, UpdateExerciseInDayRequest request)
        {
            _logger.LogInformation("Attempting to update exercise with id {ExerciseId} in workout day {DayId} of plan {PlanId} for user {UserId}.", exerciseId, dayId, workoutPlanId, userId);

            var plan = await EnsureOwnershipAsync(userId, workoutPlanId);
            var day = plan.WorkoutDays.FirstOrDefault(d => d.Id == dayId);
            if (day == null)
            {
                throw new NotFoundException($"WorkoutDay with id {dayId} not found.");
            }
            var targetExercise = day.WorkoutExercises.FirstOrDefault(e => e.Id == exerciseId);
            if (targetExercise == null)
            {
                throw new NotFoundException($"Exercise with id {exerciseId} not found in this day.");
            }

            targetExercise.Sets = request.Sets;
            targetExercise.SetOrder = request.SetOrder;
            targetExercise.Reps = request.Reps;

            await _planRepo.UpdateExerciseInDayAsync(targetExercise);

            var result = new WorkoutDayExerciseResponse
            {
                Id = targetExercise.Id,
                WorkoutDayId = targetExercise.WorkoutDayId,
                ExerciseId = targetExercise.ExerciseId,
                Sets = targetExercise.Sets,
                SetOrder = targetExercise.SetOrder,
                Reps = targetExercise.Reps
            };

            _logger.LogInformation("Successfully updated exercise with id {ExerciseId} in workout day {DayId} of plan {PlanId} for user {UserId}.", exerciseId, dayId, workoutPlanId, userId);
            return result;
        }

        public async Task DeleteExerciseFromDayAsync(Guid userId, int workoutPlanId, int dayId, int exerciseId)
        {
            _logger.LogInformation("Attempting to delete exercise with id {ExerciseId} from workout day {DayId} in plan {PlanId} for user {UserId}.", exerciseId, dayId, workoutPlanId, userId);

            var plan = await EnsureOwnershipAsync(userId, workoutPlanId);
            var day = plan.WorkoutDays.FirstOrDefault(d => d.Id == dayId);
            if (day == null)
            {
                throw new NotFoundException($"WorkoutDay with id {dayId} not found.");
            }

            var targetExercise = day.WorkoutExercises.FirstOrDefault(e => e.Id == exerciseId);
            if (targetExercise == null)
            {
                throw new NotFoundException($"Exercise with id {exerciseId} not found in this day.");
            }

            await _planRepo.DeleteExerciseFromDayAsync(exerciseId);

            _logger.LogInformation("Successfully deleted exercise with id {ExerciseId} from workout day {DayId} in plan {PlanId} for user {UserId}.", exerciseId, dayId, workoutPlanId, userId);
        }

        public async Task AddPlanToFavoritesAsync(Guid userId, int workoutPlanId)
        {
            _logger.LogInformation("Attempting to add workout plan {PlanId} to favorites for user {UserId}.", workoutPlanId, userId);

            var plan = await _planRepo.GetWorkoutPlanByIdAsync(workoutPlanId);
            if (plan == null)
            {
                throw new NotFoundException($"WorkoutPlan with id {workoutPlanId} not found.");
            }

            if (!plan.IsPublic && plan.AuthorId != userId)
            {
                throw new ForbiddenException("Cannot favorite a private plan that you do not own.");
            }
            await _planRepo.AddPlanToFavoritesAsync(userId, workoutPlanId);

            _logger.LogInformation("Successfully added workout plan {PlanId} to favorites for user {UserId}.", workoutPlanId, userId);
        }

        public async Task RemovePlanFromFavoritesAsync(Guid userId, int workoutPlanId)
        {
            _logger.LogInformation("Attempting to remove workout plan {PlanId} from favorites for user {UserId}.", workoutPlanId, userId);

            await _planRepo.RemovePlanFromFavoritesAsync(userId, workoutPlanId);

            _logger.LogInformation("Successfully removed workout plan {PlanId} from favorites for user {UserId}.", workoutPlanId, userId);
        }

        public async Task SetUserCurrentPlanAsync(Guid userId, int workoutPlanId)
        {
            _logger.LogInformation("Attempting to set workout plan {PlanId} as current for user {UserId}.", workoutPlanId, userId);

            var plan = await _planRepo.GetWorkoutPlanByIdAsync(workoutPlanId);
            if (plan == null)
            {
                throw new NotFoundException($"WorkoutPlan with id {workoutPlanId} not found.");
            }
            if (!plan.IsPublic && plan.AuthorId != userId)
            {
                throw new ForbiddenException("Cannot set a private plan that you do not own as current.");
            }
            await _planRepo.SetUserCurrentPlanAsync(userId, workoutPlanId);

            _logger.LogInformation("Successfully set workout plan {PlanId} as current for user {UserId}.", workoutPlanId, userId);
        }

        public async Task UnsetUserCurrentPlanAsync(Guid userId)
        {
            _logger.LogInformation("Attempting to unset current workout plan for user {UserId}.", userId);

            await _planRepo.UnsetUserCurrentPlanAsync(userId);

            _logger.LogInformation("Successfully unset current workout plan for user {UserId}.", userId);
        }
    }
}
