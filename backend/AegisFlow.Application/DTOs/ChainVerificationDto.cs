namespace AegisFlow.Application.DTOs;

public class ChainVerificationDto
{
    public string JobId { get; set; } = string.Empty;
    public bool IsValid { get; set; }
    public int? BrokenAtIndex { get; set; }
    public string Message { get; set; } = string.Empty;

    /// <summary>Epoch seal doğrulama sonucu.</summary>
    public bool SealValid { get; set; }

    /// <summary>Epoch seal imzası (özet).</summary>
    public string? SealSignature { get; set; }

    /// <summary>Toplam doğrulanan kayıt sayısı.</summary>
    public int ScannedRecordCount { get; set; }
}
