using KvizWebServer.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace KvizWebServer.Services
{
    public class JWTTokenService : ITokenService
    {
        private readonly IConfigurationSection _secretKey;
        private readonly string _issuer;

        public JWTTokenService(IConfiguration configuration)
        {
            _secretKey = configuration.GetSection("SecretKey");
            _issuer = configuration.GetSection("TokenIssuer").Value;
        }

        public string GenerateToken(string username)
        {
            List<Claim> claims = new List<Claim>();

            if (username == "admin")
            {
                claims.Add(new Claim(ClaimTypes.Role, "admin"));
            }
            else
            {
                claims.Add(new Claim(ClaimTypes.Role, "user"));
            }

            claims.Add(new Claim(ClaimTypes.Name, username));

            SymmetricSecurityKey secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey.Value));

            var signinCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

            var tokenOptions = new JwtSecurityToken(
                issuer: _issuer,
                claims: claims,
                expires: DateTime.Now.AddMinutes(60),
                signingCredentials: signinCredentials
            );

            string tokenString = new JwtSecurityTokenHandler().WriteToken(tokenOptions);

            return tokenString;
        }
    }
}
