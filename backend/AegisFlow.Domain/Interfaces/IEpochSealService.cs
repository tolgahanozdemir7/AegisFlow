using AegisFlow.Domain.Entities;

namespace AegisFlow.Domain.Interfaces;

/// <summary>
/// Epoch Seal Forge — her batch analiz sonunda kriptografik mühür
/// oluşturan ve doğrulayan servis.
/// </summary>
public interface IEpochSealService
{
    /// <summary>
    /// Belirli bir job için epoch seal oluşturur.
    /// Seal = HMAC-SHA256(finalHash | jobId | timestamp | recordCount | salt)
    /// </summary>
    Task<EpochSeal> ForgeSealAsync(string jobId);

    /// <summary>Mevcut seal'ı mevcut veritabanı durumuna göre doğrular.</summary>
    Task<bool> VerifySealAsync(string jobId);
}
