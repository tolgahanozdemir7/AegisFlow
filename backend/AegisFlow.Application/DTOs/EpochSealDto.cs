namespace AegisFlow.Application.DTOs;

public class EpochSealDto
{
    public string Id { get; set; } = string.Empty;
    public string JobId { get; set; } = string.Empty;
    public string FinalChainHash { get; set; } = string.Empty;
    public int RecordCount { get; set; }
    public string SealSignature { get; set; } = string.Empty;
    public DateTime SealedAtUtc { get; set; }
    public bool? LastVerificationResult { get; set; }
    public DateTime? LastVerifiedAtUtc { get; set; }
}
