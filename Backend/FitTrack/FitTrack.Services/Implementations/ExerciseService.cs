using FitTrack.Business.DTOs.Responses;
using FitTrack.DataAccess.Repositories.Interfaces;
using FitTrack.Services.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FitTrack.Services.Implementations
{
    public class ExerciseService : IExerciseService
    {
        private readonly IExerciseRepository _exerciseRepository;

        public ExerciseService(IExerciseRepository exerciseRepository)
        {
            _exerciseRepository = exerciseRepository;
        }

        public async Task<IEnumerable<ExerciseResponse>> GetPublicExercisesAsync()
        {
            var exercises = await _exerciseRepository.GetAvailableExercisesAsync();

            var result = new List<ExerciseResponse>();
            foreach (var domainModel in exercises)
            {
                result.Add(new ExerciseResponse
                {
                    Id = domainModel.Id,
                    Name = domainModel.Name,
                    Description = domainModel.Description,
                    TargetMuscleGroup = domainModel.TargetMuscleGroup,
                    DifficultyLevel = domainModel.DifficultyLevel,
                    ImageUrl = domainModel.ImageUrl,
                    VideoUrl = domainModel.VideoUrl
                });
            }

            return result;
        }
    }
}
