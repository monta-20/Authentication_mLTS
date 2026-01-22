namespace ReceiverAPI.Middleware;

public static class ClientCertificateLoggingMiddleware
{
    public static void UseClientCertificateLogging(this WebApplication app)
    {
        app.Use(async (context, next) =>
        {
            var cert = context.Connection.ClientCertificate;
            Console.WriteLine(cert != null
                ? $"[TLS] Client cert: {cert.Subject}"
                : "[TLS] No client certificate");

            await next();
        });
    }
}
