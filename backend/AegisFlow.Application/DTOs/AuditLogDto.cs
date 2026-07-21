namespace AegisFlow.Application.DTOs;

public class AuditLogDto
{
    public string Id { get; set; } = string.Empty;
    public string JobId { get; set; } = string.Empty;
    public string Verdict { get; set; } = string.Empty;
    public int? BrokenAtIndex { get; set; }
    public string? ExpectedHash { get; set; }
    public string? ActualHash { get; set; }
    public bool SealValid { get; set; }
    public int ScannedRecordCount { get; set; }
    public long AuditDurationMs { get; set; }
    public string Message { get; set; } = string.Empty;
    public string TriggerSource { get; set; } = string.Empty;
    public DateTime AuditedAtUtc { get; set; }
}
