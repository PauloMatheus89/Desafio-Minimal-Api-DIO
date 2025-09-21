using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Tokens;
using MinimalAPI.Domain.Entities;

namespace MinimalAPI.Domain.Services
{
    public class JwtServices
    {
        private readonly string _key;

        public JwtServices(IConfiguration configuration)
        {
            _key = configuration["Jwt:Key"]; // mesma chave do Program.cs
        }
        
        public string GenerateJwtToken(Administrator admnistrator)
        {
            if (string.IsNullOrEmpty(_key))
                return string.Empty;

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Email, admnistrator.Email),
                new Claim("Perfil", admnistrator.Perfil),
                new Claim(ClaimTypes.Role, admnistrator.Perfil)
            };

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
