namespace AegisFlow.Application.DTOs;

/// <summary>
/// Frontend Integrity Dashboard için birleşik veri paketi.
/// </summary>
public class IntegrityDashboardDto
{
    public int TotalJobs { get; set; }
    public int VerifiedJobs { get; set; }
    public int QuarantinedJobs { get; set; }
    public int PendingAuditJobs { get; set; }
    public IEnumerable<AuditLogDto> RecentAudits { get; set; } = [];
    public IEnumerable<QuarantineStatusDto> ActiveQuarantines { get; set; } = [];
}
