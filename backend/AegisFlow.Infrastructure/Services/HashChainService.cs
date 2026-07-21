using System.Security.Cryptography;
using System.Text;
using MongoDB.Driver;
using AegisFlow.Domain.Interfaces;
using AegisFlow.Infrastructure.Mongo;

namespace AegisFlow.Infrastructure.Services;

/// <summary>
/// HMAC-SHA256 tabanlı hash-chain doğrulama motoru.
/// Mevcut SHA256'dan yükseltildi — artık tüm hash hesaplamaları
/// secret key ile imzalanarak daha güçlü bütünlük güvencesi sağlanır.
/// </summary>
public class HashChainService : IHashChainService
{
    private readonly MongoDbContext _guardedStore;
    private readonly byte[] _hmacSigningKey;

    public HashChainService(MongoDbContext guardedStore, IHashChainKeyProvider keyProvider)
    {
        _guardedStore = guardedStore;
        _hmacSigningKey = keyProvider.GetSigningKey();
    }

    public async Task<(bool IsValid, int? BrokenAtIndex)> VerifyChainAsync(string jobId)
    {
        var results = await _guardedStore.Results
            .Find(r => r.JobId == jobId)
            .SortBy(r => r.CreatedAt)
            .ToListAsync();

        if (results.Count == 0) return (true, null);

        string prevHash = "GENESIS";

        for (int i = 0; i < results.Count; i++)
        {
            var record = results[i];
            var canonicalPayload = BuildCanonicalPayload(
                record.JobId, record.MaskedUser, record.OriginalComment,
                record.Sentiment.ToString(), record.Category?.ToString() ?? "", record.Score);

            var expectedHash = ComputeHmacHash(canonicalPayload + "|" + prevHash);

            if (!string.Equals(expectedHash, record.CurrentHash, StringComparison.OrdinalIgnoreCase))
                return (false, i);

            prevHash = record.CurrentHash;
        }

        return (true, null);
    }

    /// <summary>
    /// Kanonik veri formatı — alanların sıralı birleşimi.
    /// Bu format hem Worker (Python) hem Backend (C#) tarafında tutarlı olmalıdır.
    /// </summary>
    private static string BuildCanonicalPayload(string jobId, string maskedUser, string comment,
        string sentiment, string category, double score) =>
        $"jobId={jobId}|maskedUser={maskedUser}|comment={comment}|sentiment={sentiment}|category={category}|score={score:F4}";

    /// <summary>
    /// HMAC-SHA256 ile hash hesaplama.
    /// SHA256'dan yükseltildi — secret key ile imzalı hash.
    /// </summary>
    private string ComputeHmacHash(string input)
    {
        var inputBytes = Encoding.UTF8.GetBytes(input);
        var hashBytes = HMACSHA256.HashData(_hmacSigningKey, inputBytes);
        return Convert.ToHexString(hashBytes).ToLowerInvariant();
    }
}
