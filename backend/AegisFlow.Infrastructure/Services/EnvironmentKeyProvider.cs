using System.Text;
using Microsoft.Extensions.Configuration;

namespace AegisFlow.Infrastructure.Services;

/// <summary>
/// HMAC imzalama anahtarını environment variable'dan okuyan sağlayıcı.
/// Anahtar eksikse uygulama başlatmayı reddeder (fail-secure).
/// </summary>
public class EnvironmentKeyProvider : Domain.Interfaces.IHashChainKeyProvider
{
    private readonly byte[] _signingKey;

    public EnvironmentKeyProvider(IConfiguration configuration)
    {
        var keyValue = configuration["Security:HmacSigningKey"]
            ?? throw new InvalidOperationException(
                "AF_HMAC_SIGNING_KEY is not configured. " +
                "Set the 'Security:HmacSigningKey' configuration value or the AF_HMAC_SIGNING_KEY environment variable. " +
                "Application cannot start without a signing key.");

        if (keyValue.Length < 32)
            throw new InvalidOperationException(
                "AF_HMAC_SIGNING_KEY must be at least 32 characters long for adequate security.");

        _signingKey = Encoding.UTF8.GetBytes(keyValue);
    }

    public byte[] GetSigningKey() => _signingKey;
}
