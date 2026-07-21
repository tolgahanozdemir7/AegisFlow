using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using AegisFlow.Domain.Enums;

namespace AegisFlow.Domain.Entities;

public class AnalysisResult
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public string Id { get; set; } = string.Empty;
    public string JobId { get; set; } = string.Empty;
    public string MaskedUser { get; set; } = string.Empty;
    public string OriginalComment { get; set; } = string.Empty;
    [BsonRepresentation(BsonType.String)]
    public SentimentLabel Sentiment { get; set; }
    [BsonRepresentation(BsonType.String)]
    public CategoryLabel? Category { get; set; }
    public double Score { get; set; }
    public string PrevHash { get; set; } = string.Empty;
    public string CurrentHash { get; set; } = string.Empty;

    /// <summary>HMAC-SHA256 ile hesaplanan kayıt bütünlüğü imzası.</summary>
    public string HmacSignature { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
