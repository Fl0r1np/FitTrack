using FitTrack.Common.Exceptions;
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
    public class UserGoalRepository : IUserGoalRepository
    {
        private readonly ILogger<UserGoalRepository> _logger;
        private readonly FitTrackDbContext _context;
        private readonly IEntityMapper<UserGoal, UserGoalEM> _mapper;

        public UserGoalRepository(
            ILogger<UserGoalRepository> logger,
            FitTrackDbContext context,
            IEntityMapper<UserGoal, UserGoalEM> mapper)
        {
            _logger = logger;
            _context = context;
            _mapper = mapper;
        }

        public async Task<UserGoal> AddGoalAsync(UserGoal goal)
        {
            try
            {
                var goalEm = _mapper.ToModel(goal);
                await _context.Set<UserGoalEM>().AddAsync(goalEm);
                await _context.SaveChangesAsync();
                return _mapper.ToDomain(goalEm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding UserGoal for UserId {UserId}", goal.UserId);
                throw;
            }
        }

        public async Task<UserGoal> GetGoalByIdAsync(int id, Guid userId)
        {
            var goalEm = await _context.Set<UserGoalEM>()
                .AsNoTracking()
                .FirstOrDefaultAsync(g => g.Id == id && g.UserId == userId);
            
            return _mapper.ToDomain(goalEm);
        }

        public async Task<UserGoal> GetActiveGoalAsync(Guid userId)
        {
            var activeGoalEm = await _context.Set<UserGoalEM>()
                .AsNoTracking()
                .FirstOrDefaultAsync(g => g.UserId == userId && g.Status == UserGoalStatus.Active);
            
            return _mapper.ToDomain(activeGoalEm);
        }

        public async Task<List<UserGoal>> GetGoalsByStatusAsync(Guid userId, UserGoalStatus status, int skip, int take)
        {
            var goalsEm = await _context.Set<UserGoalEM>()
                .AsNoTracking()
                .Where(g => g.UserId == userId && g.Status == status)
                .OrderByDescending(g => g.SetAt)
                .Skip(skip)
                .Take(take)
                .ToListAsync();

            return goalsEm.Select(_mapper.ToDomain).ToList();
        }

        public async Task<List<UserGoal>> GetAllGoalsAsync(Guid userId)
        {
            var goalsEm = await _context.Set<UserGoalEM>()
                .AsNoTracking()
                .Where(g => g.UserId == userId)
                .ToListAsync();

            return goalsEm.Select(_mapper.ToDomain).ToList();
        }

        public async Task<UserGoal> UpdateGoalAsync(UserGoal goal)
        {
            try
            {
                var goalEm = _mapper.ToModel(goal);
                _context.Set<UserGoalEM>().Update(goalEm);
                await _context.SaveChangesAsync();
                return _mapper.ToDomain(goalEm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating UserGoal {Id} for UserId {UserId}", goal.Id, goal.UserId);
                throw;
            }
        }
    }
}
