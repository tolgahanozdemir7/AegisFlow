using AegisFlow.Application.DTOs;

namespace AegisFlow.Application.Services;

public interface IUploadService
{
    Task<JobDto> HandleUploadAsync(UploadRequest request);
}
