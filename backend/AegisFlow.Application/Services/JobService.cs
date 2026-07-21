using AegisFlow.Application.DTOs;
using AegisFlow.Domain.Interfaces;

namespace AegisFlow.Application.Services;

public class JobService : IJobService
{
    private readonly IAnalysisJobRepository _jobRepository;
    private readonly IAnalysisResultRepository _resultRepository;
    private readonly IHashChainService _chainVerifier;
    private readonly IReportService _reportService;
    private readonly IUserContext _userContext;
    private readonly IQuarantineService _quarantineEnforcer;
    private readonly IEpochSealService _sealForge;
    private readonly IEpochSealRepository _sealStore;

    public JobService(
        IAnalysisJobRepository jobRepository,
        IAnalysisResultRepository resultRepository,
        IHashChainService chainVerifier,
        IReportService reportService,
        IUserContext userContext,
        IQuarantineService quarantineEnforcer,
        IEpochSealService sealForge,
        IEpochSealRepository sealStore)
    {
        _jobRepository = jobRepository;
        _resultRepository = resultRepository;
        _chainVerifier = chainVerifier;
        _reportService = reportService;
        _userContext = userContext;
        _quarantineEnforcer = quarantineEnforcer;
        _sealForge = sealForge;
        _sealStore = sealStore;
    }

    public async Task<IEnumerable<JobDto>> GetAllJobsAsync()
    {
        var jobs = await _jobRepository.GetAllAsync();
        var userId = _userContext.UserId;
        jobs = jobs.Where(j => string.IsNullOrWhiteSpace(j.UserId) ? userId == "demo" : j.UserId == userId);
        return jobs.Select(MapToDto);
    }

    public async Task<JobDto?> GetJobByIdAsync(string id)
    {
        var job = await _jobRepository.GetByIdAsync(id);
        if (job is null) return null;
        var userId = _userContext.UserId;
        var owner = string.IsNullOrWhiteSpace(job.UserId) ? "demo" : job.UserId;
        if (!string.Equals(owner, userId, StringComparison.OrdinalIgnoreCase))
            return null;
        return MapToDto(job);
    }

    public async Task<SummaryDto?> GetSummaryAsync(string jobId)
    {
        var job = await RequireOwnedJob(jobId);

        var summary = await _resultRepository.GetSummaryByJobIdAsync(jobId);
        return new SummaryDto
        {
            JobId = summary.JobId,
            TotalRecords = summary.TotalRecords,
            PositiveCount = summary.PositiveCount,
            NegativeCount = summary.NegativeCount,
            NeutralCount = summary.NeutralCount,
            ComplaintCount = summary.ComplaintCount,
            PraiseCount = summary.PraiseCount,
            QuestionCount = summary.QuestionCount,
            DisappointmentCount = summary.DisappointmentCount,
            FinalHash = summary.FinalHash,
            ChainValid = summary.ChainValid
        };
    }

    public async Task<IEnumerable<ResultDto>> GetResultsAsync(string jobId)
    {
        _ = await RequireOwnedJob(jobId);
        var results = await _resultRepository.GetByJobIdAsync(jobId);
        return results.Select(MapResultToDto);
    }

    public async Task<IEnumerable<ResultDto>> GetTopCommentsAsync(string jobId)
    {
        _ = await RequireOwnedJob(jobId);
        var results = await _resultRepository.GetTopCommentsByJobIdAsync(jobId);
        return results.Select(MapResultToDto);
    }

    public async Task<ChainVerificationDto> VerifyChainAsync(string jobId)
    {
        var job = await RequireOwnedJob(jobId);

        // Hash-chain doğrulaması
        var (isValid, brokenAt) = await _chainVerifier.VerifyChainAsync(jobId);

        // Epoch seal doğrulaması
        var sealValid = await _sealForge.VerifySealAsync(jobId);
        var seal = await _sealStore.GetByJobIdAsync(jobId);

        var allResults = await _resultRepository.GetByJobIdAsync(jobId);

        return new ChainVerificationDto
        {
            JobId = jobId,
            IsValid = isValid,
            BrokenAtIndex = brokenAt,
            Message = isValid
                ? "Zincir bütünlüğü doğrulandı. Veri güvenilir."
                : $"Zincir kırılması tespit edildi: kayıt indeksi {brokenAt}.",
            SealValid = sealValid,
            SealSignature = seal?.SealSignature,
            ScannedRecordCount = allResults.Count()
        };
    }

    public async Task<byte[]> GetReportAsync(string jobId)
    {
        var job = await RequireOwnedJob(jobId);

        // Karantinadaki job'lar için rapor oluşturmayı engelle
        if (job.IsQuarantined)
            throw new InvalidOperationException(
                "Bu analiz karantinada. Veri bütünlüğü doğrulanmadan rapor oluşturulamaz.");

        return await _reportService.GeneratePdfReportAsync(job.Id);
    }

    private async Task<Domain.Entities.AnalysisJob> RequireOwnedJob(string jobId)
    {
        var job = await _jobRepository.GetByIdAsync(jobId);
        if (job is null)
            throw new InvalidOperationException("Job not found.");

        var userId = _userContext.UserId;
        var owner = string.IsNullOrWhiteSpace(job.UserId) ? "demo" : job.UserId;
        if (!string.Equals(owner, userId, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Job not found.");

        return job;
    }

    private static JobDto MapToDto(Domain.Entities.AnalysisJob job) => new()
    {
        Id = job.Id,
        FileName = job.FileName,
        Status = job.Status.ToString(),
        CreatedAt = job.CreatedAt,
        StartedAt = job.StartedAt,
        CompletedAt = job.CompletedAt,
        TotalRecords = job.TotalRecords,
        ProcessedRecords = job.ProcessedRecords,
        ErrorMessage = job.ErrorMessage
    };

    private static ResultDto MapResultToDto(Domain.Entities.AnalysisResult r) => new()
    {
        Id = r.Id,
        JobId = r.JobId,
        MaskedUser = r.MaskedUser,
        OriginalComment = r.OriginalComment,
        Sentiment = r.Sentiment.ToString(),
        Category = r.Category?.ToString(),
        Score = r.Score,
        PrevHash = r.PrevHash,
        CurrentHash = r.CurrentHash,
        CreatedAt = r.CreatedAt
    };
}
