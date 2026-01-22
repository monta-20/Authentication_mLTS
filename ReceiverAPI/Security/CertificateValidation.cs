using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Certificate;

namespace ReceiverAPI.Security;

public static class CertificateValidation
{
    public static CertificateAuthenticationEvents BuildEvents()
    {
        return new CertificateAuthenticationEvents
        {
            OnCertificateValidated = context =>
            {
                var cert = context.ClientCertificate;


                //  Vérifier présence du certificat
                if (cert == null)
                {
                    context.Fail("Missing certificate");
                    Console.WriteLine("[Certificate] Failed: Missing certificate");
                    return Task.CompletedTask;
                }

                //  Vérifier l’émetteur
                if (!cert.Issuer.Contains("CN=bank.com.tn"))
                {
                    context.Fail($"Certificate not issued by trusted CA ({cert.Issuer})");
                    return Task.CompletedTask;
                }

                //  Vérifier l’empreinte
                var allowedThumbprints = new[]
                {
                    "C7C1C8AA9B3C61CB588CEB0CC77DF469F45A584D"
                };
                if (!allowedThumbprints.Contains(cert.Thumbprint, StringComparer.OrdinalIgnoreCase))
                {
                    context.Fail($"Certificate thumbprint {cert.Thumbprint} not allowed");
                    return Task.CompletedTask;
                }

                //  Vérifier validité de la date
                if (DateTime.UtcNow < cert.NotBefore || DateTime.UtcNow > cert.NotAfter)
                {
                    context.Fail($"Certificate expired or not yet valid (Now={DateTime.UtcNow})");
                    return Task.CompletedTask;
                }

                //  Succès: créer les claims
                var claims = new[]
                {
                    new Claim(ClaimTypes.Name, cert.Subject),
                    new Claim("thumbprint", cert.Thumbprint)
                };
                context.Principal = new ClaimsPrincipal(new ClaimsIdentity(claims, "Certificate"));
                context.Success();

                Console.WriteLine("[Certificate] Validation succeeded");
                return Task.CompletedTask;
            },

            OnAuthenticationFailed = context =>
            {
                Console.WriteLine($"[Certificate] Authentication failed: {context.Exception?.Message}");
                return Task.CompletedTask;
            }
        };
    }
}
