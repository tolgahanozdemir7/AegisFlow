using AegisFlow.Domain.Interfaces;

namespace AegisFlow.Infrastructure.Services;

public class FileStorageOptions : IFileStorageOptions
{
    public string UploadPath { get; set; } = "/app/uploads";
}
