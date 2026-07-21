using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using AegisFlow.Domain.Enums;

namespace AegisFlow.Domain.Entities;

public class AnalysisJob
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public string Id { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    [BsonRepresentation(BsonType.String)]
    public JobStatus Status { get; set; } = JobStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public int TotalRecords { get; set; }
    public int ProcessedRecords { get; set; }
    public string? ErrorMessage { get; set; }

    /// <summary>Bu job için oluşturulan epoch seal kimliği.</summary>
    public string? EpochSealId { get; set; }

    /// <summary>Karantina durumu aktif mi?</summary>
    public bool IsQuarantined { get; set; }
}
