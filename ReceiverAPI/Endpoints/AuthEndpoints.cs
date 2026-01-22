using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Certificate;
using Microsoft.AspNetCore.Authorization;
using ReceiverAPI.Security;

namespace ReceiverAPI.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        app.MapPost("/auth/token",
            [Authorize(AuthenticationSchemes =
                CertificateAuthenticationDefaults.AuthenticationScheme)]
        (ClaimsPrincipal user, TokenGenerator tokenGenerator) =>
            {
                var thumb = user.FindFirst("thumbprint")?.Value ?? "";

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.Identity?.Name ?? "unknown"),
                    new Claim("cert_thumbprint", thumb)
                };

                var token = tokenGenerator.GenerateToken(claims, TimeSpan.FromMinutes(50));

                return Results.Ok(new
                {
                    access_token = token,
                    expires_in = 3000
                });
            });
    }
}
