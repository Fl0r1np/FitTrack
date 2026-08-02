using FitTrack.DataAccess.Mappers;
using FitTrack.DataAccess.Models;
using FitTrack.DataAccess.Repositories.Interfaces;
using FitTrack.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Repositories.Implementations
{
    public class ExerciseRepository : IExerciseRepository
    {
        private readonly ILogger<ExerciseRepository> _logger;
        private readonly FitTrackDbContext _context;
        private readonly IEntityMapper<Exercise, ExerciseEM> _mapper;

        public ExerciseRepository(
            ILogger<ExerciseRepository> logger,
            FitTrackDbContext context,
            IEntityMapper<Exercise, ExerciseEM> mapper)
        {
            _logger = logger;
            _context = context;
            _mapper = mapper;
        }

        public async Task<Exercise> GetExerciseByIdAsync(int id)
        {
            var exerciseEm = await _context.Set<ExerciseEM>()
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);
            
            return _mapper.ToDomain(exerciseEm);
        }

        public async Task<List<Exercise>> GetAvailableExercisesAsync()
        {
            var exercisesEm = await _context.Set<ExerciseEM>()
                .AsNoTracking()
                .Where(e => e.IsPublic)
                .ToListAsync();

            return exercisesEm.Select(_mapper.ToDomain).ToList();
        }
    }
}
