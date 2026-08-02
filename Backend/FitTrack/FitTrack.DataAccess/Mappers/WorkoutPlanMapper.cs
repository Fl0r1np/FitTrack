using FitTrack.DataAccess.Models;
using FitTrack.Domain.Entities;
using System.Linq;

namespace FitTrack.DataAccess.Mappers
{
    public class WorkoutPlanMapper : IEntityMapper<WorkoutPlan, WorkoutPlanEM>
    {
        public WorkoutPlan ToDomain(WorkoutPlanEM entityModel)
        {
            if (entityModel == null) return null;
            return new WorkoutPlan
            {
                Id = entityModel.Id,
                Name = entityModel.Name,
                Description = entityModel.Description,
                AuthorId = entityModel.AuthorId,
                Category = entityModel.Category,
                DifficultyLevel = entityModel.DifficultyLevel,
                IsPublic = entityModel.IsPublic,
                CreatedAt = entityModel.CreatedAt,
                IsDeleted = entityModel.IsDeleted
            };
        }

        public WorkoutPlanEM ToModel(WorkoutPlan domainEntity)
        {
            if (domainEntity == null) return null;
            return new WorkoutPlanEM
            {
                Id = domainEntity.Id,
                Name = domainEntity.Name,
                Description = domainEntity.Description,
                AuthorId = domainEntity.AuthorId,
                Category = domainEntity.Category,
                DifficultyLevel = domainEntity.DifficultyLevel,
                IsPublic = domainEntity.IsPublic,
                CreatedAt = domainEntity.CreatedAt,
                IsDeleted = domainEntity.IsDeleted
            };
        }
    }
}
