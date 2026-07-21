using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using AegisFlow.Domain.Enums;

namespace AegisFlow.Domain.Entities;

/// <summary>
/// Sentinel Audit Engine tarafından üretilen forensic-seviye denetim kaydı.
/// Her audit döngüsünde bir kayıt oluşturulur.
/// </summary>
public class IntegrityAuditLog
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public string Id { get; set; } = string.Empty;

    /// <summary>Denetlenen job kimliği.</summary>
    public string JobId { get; set; } = string.Empty;

    /// <summary>Audit kararı.</summary>
    [BsonRepresentation(BsonType.String)]
    public AuditVerdict Verdict { get; set; }

    /// <summary>Hash-chain kırılma noktası indeksi (varsa).</summary>
    public int? BrokenAtIndex { get; set; }

    /// <summary>Beklenen hash değeri (kırılma noktasında).</summary>
    public string? ExpectedHash { get; set; }

    /// <summary>Bulunan hash değeri (kırılma noktasında).</summary>
    public string? ActualHash { get; set; }

    /// <summary>Epoch seal doğrulama sonucu.</summary>
    public bool SealValid { get; set; }

    /// <summary>Denetim sırasında taranan toplam kayıt sayısı.</summary>
    public int ScannedRecordCount { get; set; }

    /// <summary>Audit işleminin süresi (milisaniye).</summary>
    public long AuditDurationMs { get; set; }

    /// <summary>Detaylı forensic mesaj.</summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>Denetimi tetikleyen kaynak (Sentinel, Manual, PostPipeline).</summary>
    public string TriggerSource { get; set; } = string.Empty;

    /// <summary>Denetim zamanı (UTC).</summary>
    public DateTime AuditedAtUtc { get; set; } = DateTime.UtcNow;
}
