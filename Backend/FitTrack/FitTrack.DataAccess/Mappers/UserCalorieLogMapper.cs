using FitTrack.DataAccess.Models;
using FitTrack.Domain.Entities;
using System;

namespace FitTrack.DataAccess.Mappers
{
    public class UserCalorieLogMapper : IEntityMapper<UserCalorieLog, UserCalorieLogEM>
    {
        public UserCalorieLog ToDomain(UserCalorieLogEM entityModel)
        {
            if (entityModel == null) return null;

            return new UserCalorieLog
            {
                Id = entityModel.Id,
                UserId = entityModel.UserId,
                CaloriesKcal = entityModel.CaloriesKcal,
                LoggedAt = entityModel.LoggedAt,
                Notes = entityModel.Notes
            };
        }

        public UserCalorieLogEM ToModel(UserCalorieLog domainEntity)
        {
            if (domainEntity == null) return null;

            var entity = new UserCalorieLogEM
            {
                UserId = domainEntity.UserId,
                CaloriesKcal = domainEntity.CaloriesKcal,
                LoggedAt = domainEntity.LoggedAt,
                Notes = domainEntity.Notes
            };

            if (domainEntity.Id != 0)
            {
                entity.Id = domainEntity.Id;
            }

            return entity;
        }
    }
}
