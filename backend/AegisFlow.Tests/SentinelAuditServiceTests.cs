using Microsoft.Extensions.Logging;
using Moq;
using AegisFlow.Domain.Entities;
using AegisFlow.Domain.Enums;
using AegisFlow.Domain.Interfaces;
using AegisFlow.Infrastructure.Services;
using Xunit;

namespace AegisFlow.Tests;

public class SentinelAuditServiceTests
{
    private readonly Mock<IHashChainService> _mockChainVerifier;
    private readonly Mock<IEpochSealService> _mockSealForge;
    private readonly Mock<IQuarantineService> _mockQuarantineEnforcer;
    private readonly Mock<IAnalysisJobRepository> _mockJobRepository;
    private readonly Mock<IAuditLogRepository> _mockAuditLogStore;
    private readonly Mock<ILogger<SentinelAuditService>> _mockLogger;
    
    private readonly SentinelAuditService _sut;

    public SentinelAuditServiceTests()
    {
        _mockChainVerifier = new Mock<IHashChainService>();
        _mockSealForge = new Mock<IEpochSealService>();
        _mockQuarantineEnforcer = new Mock<IQuarantineService>();
        _mockJobRepository = new Mock<IAnalysisJobRepository>();
        _mockAuditLogStore = new Mock<IAuditLogRepository>();
        _mockLogger = new Mock<ILogger<SentinelAuditService>>();

        _sut = new SentinelAuditService(
            _mockChainVerifier.Object,
            _mockSealForge.Object,
            _mockQuarantineEnforcer.Object,
            _mockJobRepository.Object,
            _mockAuditLogStore.Object,
            _mockLogger.Object
        );
    }

    [Fact]
    public async Task ExecuteAuditAsync_WhenChainAndSealValid_ReturnsTrustVerified()
    {
        // Arrange
        var jobId = "test-job-id";
        _mockChainVerifier.Setup(c => c.VerifyChainAsync(jobId))
            .ReturnsAsync((true, null));
        _mockSealForge.Setup(s => s.VerifySealAsync(jobId))
            .ReturnsAsync(true);

        // Act
        var result = await _sut.ExecuteAuditAsync(jobId, "TestTrigger");

        // Assert
        Assert.Equal(AuditVerdict.TrustVerified, result.Verdict);
        Assert.True(result.SealValid);
        Assert.Null(result.BrokenAtIndex);
        
        // No quarantine should be triggered
        _mockQuarantineEnforcer.Verify(
            q => q.EnforceQuarantineAsync(It.IsAny<string>(), It.IsAny<QuarantineReason>(), It.IsAny<string>(), It.IsAny<string>()),
            Times.Never);
            
        // Audit log should be saved
        _mockAuditLogStore.Verify(a => a.CreateAsync(It.IsAny<IntegrityAuditLog>()), Times.Once);
    }

    [Fact]
    public async Task ExecuteAuditAsync_WhenChainBroken_ReturnsBreachDetectedAndTriggersQuarantine()
    {
        // Arrange
        var jobId = "test-job-id";
        _mockChainVerifier.Setup(c => c.VerifyChainAsync(jobId))
            .ReturnsAsync((false, 42)); // Broken at index 42
        _mockSealForge.Setup(s => s.VerifySealAsync(jobId))
            .ReturnsAsync(true); // Seal itself might be technically valid over corrupted data, or irrelevant since chain is broken

        // Act
        var result = await _sut.ExecuteAuditAsync(jobId, "TestTrigger");

        // Assert
        Assert.Equal(AuditVerdict.BreachDetected, result.Verdict);
        Assert.Equal(42, result.BrokenAtIndex);
        
        // Quarantine MUST be triggered
        _mockQuarantineEnforcer.Verify(
            q => q.EnforceQuarantineAsync(jobId, QuarantineReason.ChainBroken, result.Id, It.IsAny<string>()),
            Times.Once);
    }

    [Fact]
    public async Task ExecuteAuditAsync_WhenChainValidButSealInvalid_ReturnsSealMismatchAndTriggersQuarantine()
    {
        // Arrange
        var jobId = "test-job-id";
        _mockChainVerifier.Setup(c => c.VerifyChainAsync(jobId))
            .ReturnsAsync((true, null)); 
        _mockSealForge.Setup(s => s.VerifySealAsync(jobId))
            .ReturnsAsync(false); // Epoch seal verification failed (tampering detected)

        // Act
        var result = await _sut.ExecuteAuditAsync(jobId, "TestTrigger");

        // Assert
        Assert.Equal(AuditVerdict.SealMismatch, result.Verdict);
        Assert.False(result.SealValid);
        
        // Quarantine MUST be triggered due to seal mismatch
        _mockQuarantineEnforcer.Verify(
            q => q.EnforceQuarantineAsync(jobId, QuarantineReason.SealTampered, result.Id, It.IsAny<string>()),
            Times.Once);
    }
}
