using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Core.Application.Helpers
{
    public static class JwtTokenHelper
    {
        public static string GenerateToken(
            IConfiguration configuration,
            Guid accountId,
            string username,
            string name,
            string role,
            Guid? staffId = null,
            Guid? customerId = null)
        {
            var identitySettings = configuration.GetSection("Identity");
            var issuerSigningKeys = identitySettings.GetSection("IssuerSigningKey").GetChildren();
            var firstKey = issuerSigningKeys.FirstOrDefault();

            if (firstKey == null)
                throw new InvalidOperationException("Identity IssuerSigningKey not configured");

            var issuer = firstKey["Issuer"] ?? "CORE";
            var signingKey = firstKey["SigningKey"] ?? throw new InvalidOperationException("SigningKey not configured");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, accountId.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim("username", username),
                new Claim("name", name),
                new Claim("roleCode", role),
                new Claim("scope", "admin"),
            };

            if (staffId.HasValue)
            {
                claims.Add(new Claim("staffId", staffId.Value.ToString()));
            }

            if (customerId.HasValue)
            {
                claims.Add(new Claim("customerId", customerId.Value.ToString()));
            }

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: issuer,
                claims: claims,
                expires: DateTime.UtcNow.AddDays(30),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public static string GenerateTokenForApp(
            IConfiguration configuration,
            Guid accountId,
            string username,
            string name,
            Guid customerId)
        {
            var identitySettings = configuration.GetSection("Identity");
            var issuerSigningKeys = identitySettings.GetSection("IssuerSigningKey").GetChildren();
            var firstKey = issuerSigningKeys.FirstOrDefault();

            if (firstKey == null)
                throw new InvalidOperationException("Identity IssuerSigningKey not configured");

            var issuer = firstKey["Issuer"] ?? "CORE";
            var signingKey = firstKey["SigningKey"] ?? throw new InvalidOperationException("SigningKey not configured");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, accountId.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim("username", username),
                new Claim("name", name),
                new Claim("roleCode", "Customer"),
                new Claim("scope", "app"),
                new Claim("customerId", customerId.ToString()),
            };

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: issuer,
                claims: claims,
                expires: DateTime.UtcNow.AddDays(30),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}