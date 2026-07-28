using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.DataAccess.Mappers
{
    public interface IEntityMapper<TDomain, TModel>
    {
        TModel ToModel(TDomain domainEntity); // From Domain.Entity to DataAccess.Model
        TDomain ToDomain(TModel entityModel); // From DataAccess.Model to Domain.Entity
    }
}
