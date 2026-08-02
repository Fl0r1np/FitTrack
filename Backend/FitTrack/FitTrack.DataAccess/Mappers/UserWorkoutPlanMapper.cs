using FitTrack.DataAccess.Models;
using FitTrack.Domain.Entities;

namespace FitTrack.DataAccess.Mappers
{
    public class UserWorkoutPlanMapper : IEntityMapper<UserWorkoutPlan, UserWorkoutPlansEM>
    {
        public UserWorkoutPlan ToDomain(UserWorkoutPlansEM entityModel)
        {
            if (entityModel == null) return null;
            return new UserWorkoutPlan
            {
                UserId = entityModel.UserId,
                WorkoutPlanId = entityModel.WorkoutPlanId,
                IsSelected = entityModel.IsSelected,
                IsDeleted = entityModel.IsDeleted
            };
        }

        public UserWorkoutPlansEM ToModel(UserWorkoutPlan domainEntity)
        {
            if (domainEntity == null) return null;
            return new UserWorkoutPlansEM
            {
                UserId = domainEntity.UserId,
                WorkoutPlanId = domainEntity.WorkoutPlanId,
                IsSelected = domainEntity.IsSelected,
                IsDeleted = domainEntity.IsDeleted
            };
        }
    }
}
