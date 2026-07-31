using FitTrack.DataAccess.Models;
using FitTrack.Domain.Entities;
using System;

namespace FitTrack.DataAccess.Mappers
{
    public class UserGoalMapper : IEntityMapper<UserGoal, UserGoalEM>
    {
        public UserGoal ToDomain(UserGoalEM entityModel)
        {
            if (entityModel == null) return null;
            return new UserGoal
            {
                Id = entityModel.Id,
                UserId = entityModel.UserId,
                GoalType = entityModel.GoalType,
                TargetWeightKg = entityModel.TargetWeightKg,
                SetAt = entityModel.SetAt,
                TargetDate = entityModel.TargetDate,
                Status = entityModel.Status,
                AchievedAt = entityModel.AchievedAt,
                Notes = entityModel.Notes ?? string.Empty
            };
        }

        public UserGoalEM ToModel(UserGoal domainEntity)
        {
            if (domainEntity == null) return null;
            return new UserGoalEM
            {
                Id = domainEntity.Id,
                UserId = domainEntity.UserId,
                GoalType = domainEntity.GoalType,
                TargetWeightKg = domainEntity.TargetWeightKg,
                SetAt = domainEntity.SetAt,
                TargetDate = domainEntity.TargetDate,
                Status = domainEntity.Status,
                AchievedAt = domainEntity.AchievedAt,
                Notes = domainEntity.Notes
            };
        }
    }
}
