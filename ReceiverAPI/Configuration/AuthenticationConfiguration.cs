using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Certificate;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using ReceiverAPI.Security;
using System.Text;

namespace ReceiverAPI.Configuration;

public static class AuthenticationConfiguration
{
    public static void ConfigureAuthentication(this WebApplicationBuilder builder)
    {
        builder.Services
            .AddAuthentication()
            .AddCertificate(CertificateAuthenticationDefaults.AuthenticationScheme, options =>
            {
                options.AllowedCertificateTypes = CertificateTypes.All;
                options.Events = CertificateValidation.BuildEvents();
            })
            .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                var secret = builder.Configuration["AppSettings:Secret"]!;
                var issuer = builder.Configuration["Jwt:Issuer"]!;
                var audience = builder.Configuration["Jwt:Audience"]!;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret)),
                    ValidateIssuer = true,
                    ValidIssuer = issuer,
                    ValidateAudience = true,
                    ValidAudience = audience,
                    ClockSkew = TimeSpan.Zero
                };
            });
    }
}
