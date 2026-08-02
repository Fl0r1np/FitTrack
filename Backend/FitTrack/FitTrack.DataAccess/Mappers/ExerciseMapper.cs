using FitTrack.DataAccess.Models;
using FitTrack.Domain.Entities;

namespace FitTrack.DataAccess.Mappers
{
    public class ExerciseMapper : IEntityMapper<Exercise, ExerciseEM>
    {
        public Exercise ToDomain(ExerciseEM entityModel)
        {
            if (entityModel == null) return null;
            return new Exercise
            {
                Id = entityModel.Id,
                AuthorId = entityModel.AuthorId,
                Name = entityModel.Name,
                Description = entityModel.Description,
                TargetMuscleGroup = entityModel.TargetMuscleGroup,
                DifficultyLevel = entityModel.DifficultyLevel,
                ImageUrl = entityModel.ImageUrl,
                VideoUrl = entityModel.VideoUrl,
                IsPublic = entityModel.IsPublic
            };
        }

        public ExerciseEM ToModel(Exercise domainEntity)
        {
            if (domainEntity == null) return null;
            return new ExerciseEM
            {
                Id = domainEntity.Id,
                AuthorId = domainEntity.AuthorId,
                Name = domainEntity.Name,
                Description = domainEntity.Description,
                TargetMuscleGroup = domainEntity.TargetMuscleGroup,
                DifficultyLevel = domainEntity.DifficultyLevel,
                ImageUrl = domainEntity.ImageUrl,
                VideoUrl = domainEntity.VideoUrl,
                IsPublic = domainEntity.IsPublic
            };
        }
    }
}
