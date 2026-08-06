using FitTrack.DataAccess.Models;
using FitTrack.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Mappers
{
    public class UserBodyWeightMapper : IEntityMapper<UserBodyWeight, UserBodyWeightEM>
    {
        public UserBodyWeight ToDomain(UserBodyWeightEM entityModel)
        {
            if (entityModel == null) return null;

            return new UserBodyWeight
            {
                Id = entityModel.Id,
                UserId = entityModel.UserId,
                WeightKg = entityModel.WeightKg,
                RecordedAt = entityModel.RecordedAt,
                Notes = entityModel.Notes
            };
        }

        public UserBodyWeightEM ToModel(UserBodyWeight domainModel)
        {
            if (domainModel == null) return null;

            return new UserBodyWeightEM
            {
                Id = domainModel.Id,
                UserId = domainModel.UserId,
                WeightKg = domainModel.WeightKg,
                RecordedAt = domainModel.RecordedAt,
                Notes = domainModel.Notes
            };
        }
    }
}
