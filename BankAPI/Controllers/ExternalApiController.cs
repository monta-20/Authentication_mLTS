using BankAPI.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace BankAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class ExternalApiController : ControllerBase
{
    private readonly JwtClientService _jwtService;
    private readonly IHttpClientFactory _httpFactory;
    private readonly IConfiguration _config;

    public ExternalApiController(JwtClientService jwtService, IHttpClientFactory httpFactory, IConfiguration config)
    {
        _jwtService = jwtService;
        _httpFactory = httpFactory;
        _config = config;
    }

    /// <summary>
    /// Call the protected ReceiverAPI using obtained JWT
    /// </summary>
    [HttpGet("call-api")]
    public async Task<IActionResult> CallProtectedApi()
    {
        // Obtain JWT token via mTLS handshake
        var (jwt, error) = await _jwtService.GetJwtAsync();
        if (jwt == null) return Problem(detail: $"Unable to get JWT: {error}");

        var client = _httpFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", jwt);

        // Sample XML payload
        var xmlPayload = "<Request><Amount>1000</Amount></Request>";

        // Call the protected endpoint
        var resp = await client.PostAsync(
            _config["ReceiverApi:ProtectedPaymentUrl"],
            new StringContent(xmlPayload, Encoding.UTF8, "application/xml")
        );

        var content = await resp.Content.ReadAsStringAsync();
        return resp.IsSuccessStatusCode ? Ok(content) : Problem(detail: $"Protected API failed: {resp.StatusCode}. Body: {content}");
    }
}
