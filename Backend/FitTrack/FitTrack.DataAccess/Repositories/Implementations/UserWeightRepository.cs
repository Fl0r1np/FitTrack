using FitTrack.Common.Exceptions;
using FitTrack.DataAccess.Mappers;
using FitTrack.DataAccess.Models;
using FitTrack.DataAccess.Repositories.Interfaces;
using FitTrack.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Repositories.Implementations
{
    public class UserWeightRepository : IUserWeightRepository
    {
        private readonly ILogger<UserWeightRepository> _logger;
        private readonly FitTrackDbContext _context;
        private readonly IEntityMapper<UserBodyWeight, UserBodyWeightEM> _mapper;

        public UserWeightRepository(
            ILogger<UserWeightRepository> logger,
            FitTrackDbContext context, 
            IEntityMapper<UserBodyWeight, UserBodyWeightEM> mapper)
        {
            _logger = logger;
            _context = context;
            _mapper = mapper;
        }

        public async Task<UserBodyWeight> AddWeightRecordAsync(UserBodyWeight weightDomain)
        {
            // Start an explicit transaction to ensure both updates succeed together
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var userEm = await _context.Users.FirstOrDefaultAsync(u => u.Id == weightDomain.UserId);

                if (userEm == null)
                {
                    // Warning
                    _logger.LogWarning("User with ID {UserId} not found when trying to add weight record.", weightDomain.UserId);

                    throw new UserWeightRepositoryException("User not found.");
                }

                // Insert the new UserBodyWeightEM
                var weightEm = _mapper.ToModel(weightDomain);
                await _context.Set<UserBodyWeightEM>().AddAsync(weightEm);

                // Update the main User weight field
                userEm.WeightKg = weightDomain.WeightKg;
                _context.Users.Update(userEm);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return _mapper.ToDomain(weightEm);
            }
            catch (Exception ex)
            {
                // Warning
                _logger.LogWarning("An error occurred while adding a weight record for user {UserId}.", weightDomain.UserId);
                
                await transaction.RollbackAsync();
                throw new UserWeightRepositoryException("An error occurred while adding the weight record.", new List<string> { ex.Message });
            }
        }

        public async Task<UserBodyWeight> GetLastWeightRecordAsync(Guid userId)
        {
            var lastWeightEm = await _context.Set<UserBodyWeightEM>()
                .Where(w => w.UserId == userId)
                .OrderByDescending(w => w.RecordedAt)
                .FirstOrDefaultAsync();

            return lastWeightEm == null ? null : _mapper.ToDomain(lastWeightEm);
        }

        public async Task<IEnumerable<UserBodyWeight>> GetWeightHistoryAsync(Guid userId)
        {
            var historyEm = await _context.Set<UserBodyWeightEM>()
                .Where(w => w.UserId == userId)
                .OrderBy(w => w.RecordedAt)
                .ToListAsync();

            return historyEm.Select(w => _mapper.ToDomain(w));
        }
    }
}
