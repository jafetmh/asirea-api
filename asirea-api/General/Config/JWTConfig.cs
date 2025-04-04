using System.Text;
using asirea_api.Models.Utils;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace asirea_api.General.Config
{
    public static class JWTConfig
    {
        public static IServiceCollection JWTConfiguration(this IServiceCollection services ,IConfiguration configuration) {
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
            {
                Jwt jwt = configuration.GetSection("Jwt").Get<Jwt>()!;
                var keyBytes = Encoding.UTF8.GetBytes(jwt.key);

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidateLifetime = true,
                    ValidIssuer = jwt.Issuer,
                    ValidAudience = jwt.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(keyBytes)
                };
            });
            return services;
        }
    }
}
