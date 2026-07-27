using FitTrack.Business.DTOs.Requests;
using FitTrack.Business.DTOs.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Services.Interfaces
{
    public interface IUserWeightService
    {
        Task<UserResponse> RecordWeightAsync(Guid userId, AddUserWeightRequest request);
    }
}
