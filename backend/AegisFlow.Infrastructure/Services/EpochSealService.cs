using System.Security.Cryptography;
using System.Text;
using MongoDB.Driver;
using AegisFlow.Domain.Entities;
using AegisFlow.Domain.Interfaces;
using AegisFlow.Infrastructure.Mongo;

namespace AegisFlow.Infrastructure.Services;

/// <summary>
/// Epoch Seal Forge — batch analiz sonunda kriptografik mühür oluşturur.
/// Seal = HMAC-SHA256(finalHash | jobId | sealedAt | recordCount | salt)
/// </summary>
public class EpochSealService : IEpochSealService
{
    private readonly MongoDbContext _guardedStore;
    private readonly IEpochSealRepository _sealRepository;
    private readonly IAnalysisResultRepository _resultRepository;
    private readonly byte[] _hmacSigningKey;

    public EpochSealService(
        MongoDbContext guardedStore,
        IEpochSealRepository sealRepository,
        IAnalysisResultRepository resultRepository,
        IHashChainKeyProvider keyProvider)
    {
        _guardedStore = guardedStore;
        _sealRepository = sealRepository;
        _resultRepository = resultRepository;
        _hmacSigningKey = keyProvider.GetSigningKey();
    }

    public async Task<EpochSeal> ForgeSealAsync(string jobId)
    {
        var lastResult = await _resultRepository.GetLastByJobIdAsync(jobId);
        var finalHash = lastResult?.CurrentHash ?? "EMPTY_CHAIN";

        var allResults = await _guardedStore.Results
            .Find(r => r.JobId == jobId)
            .ToListAsync();
        var recordCount = allResults.Count;

        var sealedAtUtc = DateTime.UtcNow;
        var sealSignature = ComputeSealSignature(finalHash, jobId, sealedAtUtc, recordCount);

        var seal = new EpochSeal
        {
            Id = Guid.NewGuid().ToString(),
            JobId = jobId,
            FinalChainHash = finalHash,
            RecordCount = recordCount,
            SealSignature = sealSignature,
            SealedAtUtc = sealedAtUtc
        };

        await _sealRepository.CreateAsync(seal);
        return seal;
    }

    public async Task<bool> VerifySealAsync(string jobId)
    {
        var seal = await _sealRepository.GetByJobIdAsync(jobId);
        if (seal is null) return false;

        var lastResult = await _resultRepository.GetLastByJobIdAsync(jobId);
        var currentFinalHash = lastResult?.CurrentHash ?? "EMPTY_CHAIN";

        var allResults = await _guardedStore.Results
            .Find(r => r.JobId == jobId)
            .ToListAsync();
        var currentRecordCount = allResults.Count;

        // Seal'ın oluşturulduğu andaki değerlerle yeniden hesapla
        var recomputedSignature = ComputeSealSignature(
            currentFinalHash, jobId, seal.SealedAtUtc, currentRecordCount);

        var isValid = string.Equals(seal.SealSignature, recomputedSignature,
            StringComparison.OrdinalIgnoreCase);

        // Doğrulama sonucunu kaydet
        seal.LastVerificationResult = isValid;
        seal.LastVerifiedAtUtc = DateTime.UtcNow;
        await _sealRepository.UpdateAsync(seal);

        return isValid;
    }

    /// <summary>
    /// Kriptografik mühür imzası hesaplama.
    /// Format: HMAC-SHA256(finalHash|jobId|sealedAtIso|recordCount)
    /// </summary>
    private string ComputeSealSignature(string finalHash, string jobId,
        DateTime sealedAtUtc, int recordCount)
    {
        var payload = $"{finalHash}|{jobId}|{sealedAtUtc:O}|{recordCount}";
        var inputBytes = Encoding.UTF8.GetBytes(payload);
        var hashBytes = HMACSHA256.HashData(_hmacSigningKey, inputBytes);
        return Convert.ToHexString(hashBytes).ToLowerInvariant();
    }
}
