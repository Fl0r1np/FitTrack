using FitTrack.DataAccess.Models;
using FitTrack.Domain.Entities;
using FitTrack.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Mappers
{
    public class UserMapper : IEntityMapper<User, UserEM>
    {
        public User ToDomain(UserEM entityModel)
        {
            if (entityModel == null) return null;

            return new User
            {
                Id = entityModel.Id,
                Email = entityModel.Email,
                FullName = entityModel.FullName,
                BirthDay = entityModel.BirthDay,
                Gender = entityModel.Gender,
                WeightKg = entityModel.WeightKg,
                HeightCm = entityModel.HeightCm,
                ProfilePictureUrl = entityModel.ProfilePictureFilename,
                FitnessLevel = entityModel.FitnessLevel
            };

        }

        public UserEM ToModel(User domainEntity)
        {

            if (domainEntity == null) return null;

            var entity = new UserEM
            {
                UserName = domainEntity.Email,
                Email = domainEntity.Email,
                FullName = domainEntity.FullName,
                BirthDay = domainEntity.BirthDay,
                Gender = domainEntity.Gender,
                WeightKg = domainEntity.WeightKg,
                HeightCm = domainEntity.HeightCm,
                ProfilePictureFilename = domainEntity.ProfilePictureUrl,
                FitnessLevel = domainEntity.FitnessLevel

            };

            if (domainEntity.Id != Guid.Empty)
            {
                entity.Id = domainEntity.Id;
            }

            return entity;
        }
    }
}
