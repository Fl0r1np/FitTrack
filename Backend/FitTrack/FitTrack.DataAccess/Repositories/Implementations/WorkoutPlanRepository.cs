using FitTrack.DataAccess.Mappers;
using FitTrack.DataAccess.Models;
using FitTrack.DataAccess.Repositories.Interfaces;
using FitTrack.Domain.Entities;
using FitTrack.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Repositories.Implementations
{
    public class WorkoutPlanRepository : IWorkoutPlanRepository
    {
        private readonly ILogger<WorkoutPlanRepository> _logger;
        private readonly FitTrackDbContext _context;
        private readonly IEntityMapper<WorkoutPlan, WorkoutPlanEM> _planMapper;
        private readonly IEntityMapper<WorkoutDay, WorkoutDayEM> _dayMapper;
        private readonly IEntityMapper<WorkoutDayExercise, WorkoutDayExercisesEM> _exerciseMapper;
        private readonly IEntityMapper<UserWorkoutPlan, UserWorkoutPlansEM> _userPlanMapper;

        public WorkoutPlanRepository(
            ILogger<WorkoutPlanRepository> logger,
            FitTrackDbContext context,
            IEntityMapper<WorkoutPlan, WorkoutPlanEM> planMapper,
            IEntityMapper<WorkoutDay, WorkoutDayEM> dayMapper,
            IEntityMapper<WorkoutDayExercise, WorkoutDayExercisesEM> exerciseMapper,
            IEntityMapper<UserWorkoutPlan, UserWorkoutPlansEM> userPlanMapper)
        {
            _logger = logger;
            _context = context;
            _planMapper = planMapper;
            _dayMapper = dayMapper;
            _exerciseMapper = exerciseMapper;
            _userPlanMapper = userPlanMapper;
        }

        private WorkoutPlan MapToDomainFully(WorkoutPlanEM em)
        {
            if (em == null) return null;
            var plan = _planMapper.ToDomain(em);
            
            if (em.WorkoutDays != null)
            {
                plan.WorkoutDays = em.WorkoutDays.Select(d => {
                    var day = _dayMapper.ToDomain(d);
                    if (d.WorkoutExercises != null)
                    {
                        day.WorkoutExercises = d.WorkoutExercises.Select(e => _exerciseMapper.ToDomain(e)).ToList();
                    }
                    return day;
                }).ToList();
            }
            return plan;
        }

        public async Task<WorkoutPlan> CreateWorkoutPlanAsync(WorkoutPlan plan)
        {
            var em = _planMapper.ToModel(plan);
            em.CreatedAt = DateTime.UtcNow;
            await _context.Set<WorkoutPlanEM>().AddAsync(em);
            await _context.SaveChangesAsync();
            return _planMapper.ToDomain(em);
        }

        public async Task<WorkoutPlan> GetWorkoutPlanByIdAsync(int id)
        {
            var em = await _context.Set<WorkoutPlanEM>()
                .Include(p => p.WorkoutDays)
                    .ThenInclude(d => d.WorkoutExercises)
                        .ThenInclude(e => e.Exercise)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);
            
            return MapToDomainFully(em);
        }

        public async Task<List<WorkoutPlan>> SearchPublicWorkoutPlansAsync(
            string? searchTerm, 
            WorkoutCategory? category, 
            Guid? authorId, 
            int? dayOfWeek, 
            bool sortByDifficultyDesc,
            int skip, 
            int take,
            Guid? excludeAuthorId = null)
        {
            var query = _context.Set<WorkoutPlanEM>()
                .Include(p => p.WorkoutDays)
                .Where(p => p.IsPublic && !p.IsDeleted)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(p => p.Name.Contains(searchTerm) || p.Description.Contains(searchTerm));
            }
            
            if (category.HasValue)
            {
                query = query.Where(p => p.Category == category.Value);
            }

            if (authorId.HasValue)
            {
                query = query.Where(p => p.AuthorId == authorId.Value);
            }

            if (excludeAuthorId.HasValue)
            {
                query = query.Where(p => p.AuthorId != excludeAuthorId.Value);
            }

            if (dayOfWeek.HasValue)
            {
                query = query.Where(p => p.WorkoutDays.Any(d => d.DayOfWeek == dayOfWeek.Value));
            }

            if (sortByDifficultyDesc)
            {
                query = query.OrderByDescending(p => p.DifficultyLevel);
            }
            else
            {
                query = query.OrderBy(p => p.DifficultyLevel);
            }

            var results = await query.Skip(skip).Take(take).ToListAsync();
            return results.Select(MapToDomainFully).ToList();
        }

        public async Task<List<WorkoutPlan>> GetUserFavoritePlansAsync(Guid userId)
        {
            var results = await _context.Set<UserWorkoutPlansEM>()
                .Include(up => up.WorkoutPlan)
                .Where(up => up.UserId == userId && !up.IsDeleted && !up.WorkoutPlan.IsDeleted)
                .Select(up => up.WorkoutPlan)
                .AsNoTracking()
                .ToListAsync();

            return results.Select(MapToDomainFully).ToList();
        }

        public async Task<List<WorkoutPlan>> GetUserAuthoredPlansAsync(Guid userId)
        {
            var results = await _context.Set<WorkoutPlanEM>()
                .Where(p => p.AuthorId == userId && !p.IsDeleted)
                .AsNoTracking()
                .ToListAsync();

            return results.Select(MapToDomainFully).ToList();
        }

        public async Task<WorkoutPlan> GetUserCurrentPlanAsync(Guid userId)
        {
            var em = await _context.Set<UserWorkoutPlansEM>()
                .Include(up => up.WorkoutPlan)
                    .ThenInclude(p => p.WorkoutDays)
                        .ThenInclude(d => d.WorkoutExercises)
                            .ThenInclude(e => e.Exercise)
                .AsNoTracking()
                .FirstOrDefaultAsync(up => up.UserId == userId && up.IsSelected && !up.IsDeleted && !up.WorkoutPlan.IsDeleted);

            return MapToDomainFully(em?.WorkoutPlan);
        }

        public async Task<WorkoutPlan> UpdateWorkoutPlanAsync(WorkoutPlan plan)
        {
            var em = _planMapper.ToModel(plan);
            _context.Set<WorkoutPlanEM>().Update(em);
            await _context.SaveChangesAsync();
            return _planMapper.ToDomain(em);
        }

        public async Task DeleteWorkoutPlanAsync(int id)
        {
            var em = await _context.Set<WorkoutPlanEM>().FindAsync(id);
            if (em != null)
            {
                em.IsDeleted = true;
                _context.Set<WorkoutPlanEM>().Update(em);
                await _context.SaveChangesAsync();
            }
            else
            {
                _logger.LogWarning($"Attempted to delete non-existent WorkoutPlan with ID {id}");
            }

        }

        public async Task AddWorkoutDayAsync(WorkoutDay day)
        {
            var em = _dayMapper.ToModel(day);
            await _context.Set<WorkoutDayEM>().AddAsync(em);
            await _context.SaveChangesAsync();
            day.Id = em.Id;
        }

        public async Task UpdateWorkoutDayAsync(WorkoutDay day)
        {
            var em = _dayMapper.ToModel(day);
            _context.Set<WorkoutDayEM>().Update(em);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteWorkoutDayAsync(int dayId)
        {
            var em = await _context.Set<WorkoutDayEM>().FindAsync(dayId);
            if (em != null)
            {
                _context.Set<WorkoutDayEM>().Remove(em);
                await _context.SaveChangesAsync();
            }
            else
            {
                _logger.LogWarning($"Attempted to delete non-existent WorkoutDay with ID {dayId}");
            }
        }

        public async Task AddExerciseToDayAsync(WorkoutDayExercise exercise)
        {
            var em = _exerciseMapper.ToModel(exercise);
            await _context.Set<WorkoutDayExercisesEM>().AddAsync(em);
            await _context.SaveChangesAsync();
            exercise.Id = em.Id;
        }

        public async Task UpdateExerciseInDayAsync(WorkoutDayExercise exercise)
        {
            var em = _exerciseMapper.ToModel(exercise);
            _context.Set<WorkoutDayExercisesEM>().Update(em);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteExerciseFromDayAsync(int workoutDayExerciseId)
        {
            var em = await _context.Set<WorkoutDayExercisesEM>().FindAsync(workoutDayExerciseId);
            if (em != null)
            {
                _context.Set<WorkoutDayExercisesEM>().Remove(em);
                await _context.SaveChangesAsync();
            }
            else
            {
                _logger.LogWarning($"Attempted to delete non-existent WorkoutDayExercise with ID {workoutDayExerciseId}");
            }
        }

        public async Task AddPlanToFavoritesAsync(Guid userId, int workoutPlanId)
        {
            var existing = await _context.Set<UserWorkoutPlansEM>()
                .FirstOrDefaultAsync(x => x.UserId == userId && x.WorkoutPlanId == workoutPlanId);

            if (existing != null)
            {
                existing.IsDeleted = false;
                _context.Set<UserWorkoutPlansEM>().Update(existing);
            }
            else
            {
                await _context.Set<UserWorkoutPlansEM>().AddAsync(new UserWorkoutPlansEM
                {
                    UserId = userId,
                    WorkoutPlanId = workoutPlanId,
                    IsSelected = false,
                    IsDeleted = false
                });
            }
            await _context.SaveChangesAsync();
        }

        public async Task RemovePlanFromFavoritesAsync(Guid userId, int workoutPlanId)
        {
            var existing = await _context.Set<UserWorkoutPlansEM>()
                .FirstOrDefaultAsync(x => x.UserId == userId && x.WorkoutPlanId == workoutPlanId);

            if (existing != null)
            {
                existing.IsDeleted = true;
                existing.IsSelected = false; // also unselect if removed
                _context.Set<UserWorkoutPlansEM>().Update(existing);
                await _context.SaveChangesAsync();
            }
            else
            {
                _logger.LogWarning($"Attempted to remove non-existent favorite plan for User {userId} and WorkoutPlan {workoutPlanId}");
            }
        }

        public async Task SetUserCurrentPlanAsync(Guid userId, int workoutPlanId)
        {
            // First, unset any existing selected plan
            var existingSelected = await _context.Set<UserWorkoutPlansEM>()
                .Where(x => x.UserId == userId && x.IsSelected)
                .ToListAsync();

            foreach (var item in existingSelected)
            {
                item.IsSelected = false;
                _context.Set<UserWorkoutPlansEM>().Update(item);
            }

            // Now set the new one
            var newSelected = await _context.Set<UserWorkoutPlansEM>()
                .FirstOrDefaultAsync(x => x.UserId == userId && x.WorkoutPlanId == workoutPlanId);

            if (newSelected != null)
            {
                newSelected.IsSelected = true;
                newSelected.IsDeleted = false;
                _context.Set<UserWorkoutPlansEM>().Update(newSelected);
            }
            else
            {
                await _context.Set<UserWorkoutPlansEM>().AddAsync(new UserWorkoutPlansEM
                {
                    UserId = userId,
                    WorkoutPlanId = workoutPlanId,
                    IsSelected = true,
                    IsDeleted = false
                });
            }

            await _context.SaveChangesAsync();
        }

        public async Task UnsetUserCurrentPlanAsync(Guid userId)
        {
            var existingSelected = await _context.Set<UserWorkoutPlansEM>()
                .Where(x => x.UserId == userId && x.IsSelected)
                .ToListAsync();

            foreach (var item in existingSelected)
            {
                item.IsSelected = false;
                _context.Set<UserWorkoutPlansEM>().Update(item);
            }

            await _context.SaveChangesAsync();
        }
    }
}
