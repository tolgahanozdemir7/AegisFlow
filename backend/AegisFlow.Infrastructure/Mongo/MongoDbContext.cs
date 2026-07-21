using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Driver;
using AegisFlow.Domain.Entities;

namespace AegisFlow.Infrastructure.Mongo;

public class MongoDbContext
{
    private readonly IMongoDatabase _db;

    static MongoDbContext()
    {
        var pack = new ConventionPack
        {
            new CamelCaseElementNameConvention(),
            new IgnoreExtraElementsConvention(true),
            new EnumRepresentationConvention(BsonType.String)
        };
        ConventionRegistry.Register("AegisFlowConventions", pack, _ => true);
    }

    public MongoDbContext(IOptions<MongoSettings> settings)
    {
        var client = new MongoClient(settings.Value.ConnectionString);
        _db = client.GetDatabase(settings.Value.DatabaseName);

        EnsureIndexes();
    }

    // ── Koleksiyonlar ──────────────────────────────────────────────
    public IMongoCollection<AnalysisJob> Jobs =>
        _db.GetCollection<AnalysisJob>("analysis_jobs");

    public IMongoCollection<AnalysisResult> Results =>
        _db.GetCollection<AnalysisResult>("analysis_results");

    public IMongoCollection<EpochSeal> EpochSeals =>
        _db.GetCollection<EpochSeal>("epoch_seals");

    public IMongoCollection<IntegrityAuditLog> AuditLogs =>
        _db.GetCollection<IntegrityAuditLog>("integrity_audit_logs");

    public IMongoCollection<QuarantineRecord> QuarantineRecords =>
        _db.GetCollection<QuarantineRecord>("quarantine_records");

    // ── İndeksler ──────────────────────────────────────────────────
    private void EnsureIndexes()
    {
        // AnalysisResult: jobId + createdAt bileşik indeks (sıralı sorgular için)
        var resultIndexKeys = Builders<AnalysisResult>.IndexKeys
            .Ascending(r => r.JobId)
            .Ascending(r => r.CreatedAt);
        Results.Indexes.CreateOne(new CreateIndexModel<AnalysisResult>(
            resultIndexKeys, new CreateIndexOptions { Name = "ix_results_jobId_createdAt" }));

        // EpochSeal: jobId üzerinde benzersiz indeks
        var sealIndexKeys = Builders<EpochSeal>.IndexKeys.Ascending(s => s.JobId);
        EpochSeals.Indexes.CreateOne(new CreateIndexModel<EpochSeal>(
            sealIndexKeys, new CreateIndexOptions { Name = "ix_seals_jobId", Unique = true }));

        // AuditLog: jobId + auditedAtUtc bileşik indeks
        var auditIndexKeys = Builders<IntegrityAuditLog>.IndexKeys
            .Ascending(a => a.JobId)
            .Descending(a => a.AuditedAtUtc);
        AuditLogs.Indexes.CreateOne(new CreateIndexModel<IntegrityAuditLog>(
            auditIndexKeys, new CreateIndexOptions { Name = "ix_audit_jobId_time" }));

        // QuarantineRecord: jobId + isActive bileşik indeks
        var quarantineIndexKeys = Builders<QuarantineRecord>.IndexKeys
            .Ascending(q => q.JobId)
            .Ascending(q => q.IsActive);
        QuarantineRecords.Indexes.CreateOne(new CreateIndexModel<QuarantineRecord>(
            quarantineIndexKeys, new CreateIndexOptions { Name = "ix_quarantine_jobId_active" }));
    }
}
