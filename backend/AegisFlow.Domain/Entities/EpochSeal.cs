using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace AegisFlow.Domain.Entities;

/// <summary>
/// Her batch analiz tamamlandığında oluşturulan kriptografik mühür.
/// Batch seviyesinde veri bütünlüğü doğrulamasını sağlar.
/// Seal = HMAC-SHA256(finalHash | jobId | timestamp | recordCount | salt)
/// </summary>
public class EpochSeal
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public string Id { get; set; } = string.Empty;

    /// <summary>İlgili analiz job'unun kimliği.</summary>
    public string JobId { get; set; } = string.Empty;

    /// <summary>Zincirin son kaydının hash değeri.</summary>
    public string FinalChainHash { get; set; } = string.Empty;

    /// <summary>Mühür oluşturulurken işlenen toplam kayıt sayısı.</summary>
    public int RecordCount { get; set; }

    /// <summary>
    /// Kriptografik mühür imzası.
    /// HMAC-SHA256 ile hesaplanmış bütünlük özeti.
    /// </summary>
    public string SealSignature { get; set; } = string.Empty;

    /// <summary>Mühür oluşturulma anı (UTC).</summary>
    public DateTime SealedAtUtc { get; set; } = DateTime.UtcNow;

    /// <summary>Son doğrulama sonucu.</summary>
    public bool? LastVerificationResult { get; set; }

    /// <summary>Son doğrulama tarihi (UTC).</summary>
    public DateTime? LastVerifiedAtUtc { get; set; }
}
