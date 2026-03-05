using TalkingAppMvp.APP.Report.Domain.ValueObjects;

namespace TalkingAppMvp.APP.Report.Application.Interfaces;

public interface IFileStorageService
{
    Task<FileMetadata> StoreFileAsync(byte[] fileContent, string fileName, string contentType, CancellationToken cancellationToken);
    Task<byte[]> RetrieveFileAsync(string filePath, CancellationToken cancellationToken);
    Task DeleteFileAsync(string filePath, CancellationToken cancellationToken);
    Task<string> GenerateDownloadUrlAsync(string filePath, TimeSpan expiresIn);
}




