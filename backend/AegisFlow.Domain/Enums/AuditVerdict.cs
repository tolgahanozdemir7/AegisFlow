namespace AegisFlow.Domain.Enums;

/// <summary>
/// Sentinel audit engine tarafından üretilen bütünlük kararları.
/// </summary>
public enum AuditVerdict
{
    /// <summary>Hash-chain ve epoch seal doğrulaması başarılı.</summary>
    TrustVerified,

    /// <summary>Hash-chain kırılması tespit edildi.</summary>
    BreachDetected,

    /// <summary>Epoch seal tutarsızlığı tespit edildi.</summary>
    SealMismatch,

    /// <summary>Doğrulama sırasında beklenmeyen hata oluştu.</summary>
    AuditFaulted
}
