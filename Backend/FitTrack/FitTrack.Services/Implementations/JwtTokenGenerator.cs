using FitTrack.Common.Settings;
using FitTrack.DataAccess.Models;
using FitTrack.Services.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace FitTrack.Services.Implementations
{
    public class JwtTokenGenerator : IJwtTokenGenerator
    {
        private readonly ILogger<JwtTokenGenerator> _logger;
        private readonly JwtSettings _jwtSettings;

        public JwtTokenGenerator(
            ILogger<JwtTokenGenerator> logger,
            IOptions<JwtSettings> jwtSettings
            )
        {
            _logger = logger;
            _jwtSettings = jwtSettings.Value;
        }

        public string GenerateToken(UserEM user)
        {

            _logger.LogInformation("JWT Token generating attempt for user with ID: {UserId}", user.Id);

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_jwtSettings.Secret);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email!),
                new Claim(ClaimTypes.Name, user.FullName)
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes),
                Issuer = _jwtSettings.Issuer,
                Audience = _jwtSettings.Audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            var result = tokenHandler.WriteToken(token);

            _logger.LogInformation("JWT Token generated successfully for user with ID: {UserId}", user.Id);

            return result;

        }
    }
}
