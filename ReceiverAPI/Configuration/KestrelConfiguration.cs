using Microsoft.AspNetCore.Server.Kestrel.Https;

namespace ReceiverAPI.Configuration;

public static class KestrelConfiguration
{
    public static void ConfigureKestrelWithMTls(this WebApplicationBuilder builder)
    {
        builder.WebHost.ConfigureKestrel(opt =>
        {
            opt.ConfigureHttpsDefaults(https =>
            {
                //  Mutual TLS: client certificate is mandatory
                https.ClientCertificateMode =
                    ClientCertificateMode.RequireCertificate;
            });
        });
    }
}
