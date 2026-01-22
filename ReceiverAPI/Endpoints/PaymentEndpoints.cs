using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ReceiverAPI.Endpoints;

public static class PaymentEndpoints
{
    public static void MapPaymentEndpoints(this WebApplication app)
    {
        app.MapPost("/payment/receiveCreditTransferFromIPS",
            [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        async (HttpRequest request, ClaimsPrincipal user) =>
            {
                using var reader = new StreamReader(request.Body);
                var xml = await reader.ReadToEndAsync();

                Console.WriteLine($"Received from {user.Identity?.Name}");
                Console.WriteLine(xml);

                return Results.Ok(new { status = "success" });
            });
    }
}
