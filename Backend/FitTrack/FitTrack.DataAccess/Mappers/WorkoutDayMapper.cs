using FitTrack.DataAccess.Models;
using FitTrack.Domain.Entities;

namespace FitTrack.DataAccess.Mappers
{
    public class WorkoutDayMapper : IEntityMapper<WorkoutDay, WorkoutDayEM>
    {
        public WorkoutDay ToDomain(WorkoutDayEM entityModel)
        {
            if (entityModel == null) return null;
            return new WorkoutDay
            {
                Id = entityModel.Id,
                WorkoutPlanId = entityModel.WorkoutPlanId,
                Name = entityModel.Name,
                DayOfWeek = entityModel.DayOfWeek
            };
        }

        public WorkoutDayEM ToModel(WorkoutDay domainEntity)
        {
            if (domainEntity == null) return null;
            return new WorkoutDayEM
            {
                Id = domainEntity.Id,
                WorkoutPlanId = domainEntity.WorkoutPlanId,
                Name = domainEntity.Name,
                DayOfWeek = domainEntity.DayOfWeek
            };
        }
    }
}
