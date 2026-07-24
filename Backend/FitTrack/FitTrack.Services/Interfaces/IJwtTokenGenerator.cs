using FitTrack.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Services.Interfaces
{
    public interface IJwtTokenGenerator
    {
        /// <summary>
        /// Generates a JWT token for the given user.
        /// </summary>
        /// <param name="user">
        /// A <see cref="UserEM"/> object representing the user for whom the token is being generated.
        /// </param>
        /// <returns>
        /// Returns a string representing the generated JWT token.
        /// </returns>
        string GenerateToken(UserEM user);
    }
}
