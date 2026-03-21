using System.IdentityModel.Tokens.Jwt;
using System.Security;
using System.Security.Claims;
using System.Text;
using asirea_api.IServices;
using asirea_api.Models;
using asirea_api.Models.Utils;
using Microsoft.IdentityModel.Tokens;

namespace asirea_api.Services
{
    public class AuthenticationToken : IAuthenticationToken
    {
        private readonly IConfiguration _configuration;
        public AuthenticationToken(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        //asirea api jwt token
        public string GenerateJwtToken(User user)
        {
            var token_handler = new JwtSecurityTokenHandler();
            var jwt = _configuration.GetSection("Jwt").Get<Jwt>()!;
            var jwt_byteKey = Encoding.UTF8.GetBytes(jwt.key);

            var key = new SymmetricSecurityKey(jwt_byteKey);
            var singInCredential = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature);

            var token_descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(JwtRegisteredClaimNames.Email, user.Email),
                    new Claim(JwtRegisteredClaimNames.Sub, jwt.Subject),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim(JwtRegisteredClaimNames.Iat, DateTime.UtcNow.ToString()),
                }),
                Issuer = jwt.Issuer,
                Audience = jwt.Audience,
                Expires = DateTime.UtcNow.AddDays(1),
                SigningCredentials = singInCredential,
            };
            var token = token_handler.CreateToken(token_descriptor);

            return token_handler.WriteToken(token);
        }
    }
}
