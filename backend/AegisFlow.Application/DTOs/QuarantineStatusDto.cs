namespace AegisFlow.Application.DTOs;

public class QuarantineStatusDto
{
    public string Id { get; set; } = string.Empty;
    public string JobId { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime QuarantinedAtUtc { get; set; }
    public DateTime? ReleasedAtUtc { get; set; }
    public string? ReleasedBy { get; set; }
    public string Description { get; set; } = string.Empty;
}
