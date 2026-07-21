namespace AegisFlow.Domain.Interfaces;

/// <summary>
/// HMAC imzalama anahtarı sağlayıcısı.
/// Anahtarı environment variable'dan güvenli şekilde okur.
/// </summary>
public interface IHashChainKeyProvider
{
    byte[] GetSigningKey();
}
