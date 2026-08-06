using FitTrack.DataAccess.Mappers;
using FitTrack.DataAccess.Repositories.Interfaces;
using FitTrack.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Repositories.Implementations
{
    public class UserCalorieLogRepository : IUserCalorieLogRepository
    {
        private readonly FitTrackDbContext _context;
        private readonly UserCalorieLogMapper _mapper;
        private readonly ILogger<UserCalorieLogRepository> _logger;

        public UserCalorieLogRepository(FitTrackDbContext context, ILogger<UserCalorieLogRepository> logger)
        {
            _context = context;
            _mapper = new UserCalorieLogMapper();
            _logger = logger;
        }

        public async Task<UserCalorieLog> AddLogAsync(UserCalorieLog log)
        {
            try
            {
                var entity = _mapper.ToModel(log);
                _context.UserCalorieLogs.Add(entity);
                await _context.SaveChangesAsync();
                return _mapper.ToDomain(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while adding calorie log for user {UserId}", log.UserId);
                throw new InvalidOperationException("Could not add calorie log.", ex);
            }
        }

        public async Task<List<UserCalorieLog>> GetLogsByDateAsync(Guid userId, DateTime date)
        {
            var logs = await _context.UserCalorieLogs
                .Where(c => c.UserId == userId && c.LoggedAt.Date == date.Date)
                .ToListAsync();

            return logs.Select(l => _mapper.ToDomain(l)).ToList();
        }

        public async Task<List<UserCalorieLog>> GetLogsByDateRangeAsync(Guid userId, DateTime startDate, DateTime endDate)
        {
            var logs = await _context.UserCalorieLogs
                .Where(c => c.UserId == userId && c.LoggedAt.Date >= startDate.Date && c.LoggedAt.Date <= endDate.Date)
                .ToListAsync();

            return logs.Select(l => _mapper.ToDomain(l)).ToList();
        }
    }
}
