using System.Security.Cryptography.X509Certificates;
using Microsoft.Extensions.Logging;

namespace BankAPI.Services;

public static class CertificateLoader
{
    /// <summary>
    /// Load a client certificate either from a PFX file or by searching the certificate store using a thumbprint.
    /// </summary>
    public static X509Certificate2? Load(string? pfxPath, string? pfxPassword, string? thumbprint, ILogger logger)
    {
        // Load certificate from PFX file if path is provided
        if (!string.IsNullOrWhiteSpace(pfxPath))
        {
            try
            {
                return new X509Certificate2(
                    pfxPath!,
                    pfxPassword!,
                    // Ensures private key is accessible and exportable
                    X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.PersistKeySet | X509KeyStorageFlags.Exportable
                );
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to load certificate from PFX path '{Path}'", pfxPath);
                return null;
            }
        }

        // Otherwise, try to find certificate in store by thumbprint
        if (!string.IsNullOrWhiteSpace(thumbprint))
        {
            try
            {
                X509Certificate2? found = null;
                foreach (var location in new[] { StoreLocation.CurrentUser, StoreLocation.LocalMachine })
                {
                    using var store = new X509Store(StoreName.My, location);
                    store.Open(OpenFlags.ReadOnly);
                    found = store.Certificates.Find(X509FindType.FindByThumbprint, thumbprint, validOnly: false)
                        .OfType<X509Certificate2>().FirstOrDefault();
                    store.Close();
                    if (found != null) break;
                }
                if (found != null) return found;

                logger.LogWarning("Certificate with thumbprint '{Thumb}' not found in stores", thumbprint);
                return null;
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to find certificate by thumbprint '{Thumb}'", thumbprint);
                return null;
            }
        }

        logger.LogWarning("No client certificate configuration provided (neither PFX path nor thumbprint)");
        return null;
    }
}
