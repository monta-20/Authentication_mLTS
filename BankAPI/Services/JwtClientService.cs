using System.Net.Security;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace BankAPI.Services;

public class JwtClientService
{
    private readonly IConfiguration _config;
    private readonly ILogger<JwtClientService> _logger;

    public JwtClientService(IConfiguration config, ILogger<JwtClientService> logger)
    {
        _config = config;
        _logger = logger;
    }

    /// <summary>
    /// Request a JWT token from ReceiverAPI using client certificate (mTLS)
    /// </summary>
    public async Task<(string? token, string? error)> GetJwtAsync()
    {
        var receiverBase = _config["ReceiverApi:BaseUrl"];

        // Load the client certificate
        var cert = CertificateLoader.Load(
            _config["ClientCertificate:Path"],
            _config["ClientCertificate:Password"],
            _config["ClientCertificate:Thumbprint"],
            _logger
        );
        if (cert == null) return (null, "Client certificate not found or could not be loaded.");

        // Configure HttpClientHandler for mTLS
        var handler = new HttpClientHandler
        {
            ClientCertificateOptions = ClientCertificateOption.Manual,
            SslProtocols = SslProtocols.Tls13 | SslProtocols.Tls12
        };
        handler.ClientCertificates.Add(cert);

        using var client = new HttpClient(handler) { BaseAddress = new Uri(receiverBase) };

        try
        {
            var resp = await client.PostAsync("/auth/token", null);
            var body = await resp.Content.ReadAsStringAsync();

            if (!resp.IsSuccessStatusCode)
                return (null, $"Token endpoint returned {(int)resp.StatusCode}: {body}");

            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.TryGetProperty("access_token", out var tokEl))
                return (tokEl.GetString(), null);

            return (null, "Token response did not contain 'access_token'");
        }
        catch (Exception ex)
        {
            return (null, $"Exception calling token endpoint: {ex.Message}");
        }
    }
}
