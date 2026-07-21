using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Business.DTOs.Requests
{
    public class LoginUserRequest
    {
        public string Email { get; set; } = string.Empty;   
        public string Password { get; set; } = string.Empty;
    }
}
