using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using AegisFlow.Domain.Enums;

namespace AegisFlow.Domain.Entities;

/// <summary>
/// Veri bütünlüğü ihlali tespit edilen job'ların karantina kaydı.
/// Karantina aktifken job salt-okunur erişime kısıtlanır.
/// </summary>
public class QuarantineRecord
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public string Id { get; set; } = string.Empty;

    /// <summary>Karantinaya alınan job kimliği.</summary>
    public string JobId { get; set; } = string.Empty;

    /// <summary>Karantina gerekçesi.</summary>
    [BsonRepresentation(BsonType.String)]
    public QuarantineReason Reason { get; set; }

    /// <summary>Karantinayı tetikleyen audit kaydının kimliği.</summary>
    public string? AuditLogId { get; set; }

    /// <summary>Karantina hâlâ aktif mi?</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Karantinaya alma zamanı (UTC).</summary>
    public DateTime QuarantinedAtUtc { get; set; } = DateTime.UtcNow;

    /// <summary>Karantina kaldırılma zamanı (UTC).</summary>
    public DateTime? ReleasedAtUtc { get; set; }

    /// <summary>Karantinayı kaldıran kullanıcı (varsa).</summary>
    public string? ReleasedBy { get; set; }

    /// <summary>Detaylı açıklama.</summary>
    public string Description { get; set; } = string.Empty;
}
