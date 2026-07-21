namespace AegisFlow.Domain.Enums;

/// <summary>
/// Bir analiz job'unun karantinaya alınma gerekçesi.
/// </summary>
public enum QuarantineReason
{
    /// <summary>Hash-chain bütünlüğü kırıldı.</summary>
    ChainBroken,

    /// <summary>Epoch seal doğrulaması başarısız oldu.</summary>
    SealTampered,

    /// <summary>Yönetici tarafından manuel olarak kilitlendi.</summary>
    ManualLock,

    /// <summary>Kayıt sayısı tutarsızlığı tespit edildi.</summary>
    RecordCountMismatch
}
