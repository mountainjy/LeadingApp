using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace LeadingEndApp.Server.Helper
{
    /// <summary>
    /// JWT 工具类
    /// </summary>
    public class JwtHelper
    {
        private readonly IConfiguration _config;
        private readonly string _issuer;
        private readonly string _audience;
        private readonly string _secretKey;
        private readonly int _expireMin;

        public JwtHelper(IConfiguration config)
        {
            _config = config;
            var jwtSection = config.GetSection("Jwt");
            _issuer = jwtSection["Issuer"]!;
            _audience = jwtSection["Audience"]!;
            _secretKey = jwtSection["SecretKey"]!;
            _expireMin = int.Parse(jwtSection["ExpiresMinutes"]!);
        }

        /// <summary>
        /// 生成JWT Token
        /// </summary>
        public string GenerateToken(int userId, string userName, string perms)
        {
            var claims = new List<Claim>
            {
                new Claim("UserId", userId.ToString()),
                new Claim("UserName", userName),
                new Claim("Perms", perms)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _issuer,
                audience: _audience,
                claims: claims,
                expires: DateTime.Now.AddMinutes(_expireMin),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
