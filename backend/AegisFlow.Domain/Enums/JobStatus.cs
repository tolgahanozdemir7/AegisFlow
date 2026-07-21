namespace AegisFlow.Domain.Enums;

public enum JobStatus
{
    Pending,
    Running,
    Completed,
    Failed,

    /// <summary>Veri bütünlüğü ihlali nedeniyle karantinaya alındı.</summary>
    Quarantined
}
