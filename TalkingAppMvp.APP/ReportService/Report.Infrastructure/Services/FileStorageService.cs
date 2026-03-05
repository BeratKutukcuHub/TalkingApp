using Microsoft.Extensions.Options;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Report.Application.Interfaces;
using TalkingAppMvp.APP.Report.Domain.Enums;
using TalkingAppMvp.APP.Report.Domain.Exceptions;
using TalkingAppMvp.APP.Report.Domain.ValueObjects;
using TalkingAppMvp.APP.Report.Infrastructure.Configuration;

namespace TalkingAppMvp.APP.Report.Infrastructure.Services;

public class FileStorageService : IFileStorageService
{
    private readonly FileStorageSettings _settings;
    private readonly ILogSerilog<FileStorageService> _logger;

    public FileStorageService(IOptions<FileStorageSettings> settings, ILogSerilog<FileStorageService> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<FileMetadata> StoreFileAsync(
        byte[] fileContent,
        string fileName,
        string contentType,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (fileContent.Length > _settings.MaxFileSizeBytes)
            {
                throw new FileStorageException(
                    nameof(FileStorageService),
                    nameof(StoreFileAsync),
                    $"File size exceeds maximum allowed size of {_settings.MaxFileSizeBytes} bytes");
            }

            var format = contentType.Contains("excel") || contentType.Contains("spreadsheet") 
                ? FileFormat.Excel 
                : FileFormat.Pdf;
            
            var folder = format == FileFormat.Excel ? _settings.ExcelFolder : _settings.PdfFolder;
            var foldersPath = Path.Combine(_settings.BasePath, "Folders");
            var directoryPath = Path.Combine(foldersPath, folder);

            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }

            var extension = format == FileFormat.Excel ? ".xlsx" : ".pdf";
            var uniqueFileName = $"{Path.GetFileNameWithoutExtension(fileName)}_{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(directoryPath, uniqueFileName);

            await File.WriteAllBytesAsync(filePath, fileContent, cancellationToken);

            var downloadUrl = filePath;
            var expiresAt = DateTime.UtcNow.AddDays(7);

            var logSource = new LogSource(nameof(FileStorageService), nameof(StoreFileAsync));
            return new FileMetadata(uniqueFileName, filePath, fileContent.Length, contentType, downloadUrl, expiresAt);
        }
        catch (FileStorageException)
        {
            throw;
        }
        catch (Exception ex)
        {
            var logSource = new LogSource(nameof(FileStorageService), nameof(StoreFileAsync));
            _logger.Error("Failed to save file {FileName}", ex, logSource, fileName);
            throw new FileStorageException(nameof(FileStorageService), nameof(StoreFileAsync), "File save operation failed");
        }
    }

    public async Task<byte[]> RetrieveFileAsync(string filePath, CancellationToken cancellationToken = default)
    {
        try
        {
            if (!File.Exists(filePath))
            {
                throw new FileStorageException(
                    nameof(FileStorageService),
                    nameof(RetrieveFileAsync),
                    $"File not found at path: {filePath}");
            }

            var fileContent = await File.ReadAllBytesAsync(filePath, cancellationToken);

            var logSource = new LogSource(nameof(FileStorageService), nameof(RetrieveFileAsync));
            return fileContent;
        }
        catch (FileStorageException)
        {
            throw;
        }
        catch (Exception ex)
        {
            var logSource = new LogSource(nameof(FileStorageService), nameof(RetrieveFileAsync));
            _logger.Error("Failed to retrieve file from {FilePath}", ex, logSource, filePath);
            throw new FileStorageException(nameof(FileStorageService), nameof(RetrieveFileAsync), "File retrieval failed");
        }
    }

    public async Task DeleteFileAsync(string filePath, CancellationToken cancellationToken = default)
    {
        try
        {
            if (!File.Exists(filePath))
            {
                var logSource = new LogSource(nameof(FileStorageService), nameof(DeleteFileAsync));
                _logger.Warning("File not found for deletion at {FilePath}", logSource, filePath);
                return;
            }

            await Task.Run(() => File.Delete(filePath), cancellationToken);

            var logSourceSuccess = new LogSource(nameof(FileStorageService), nameof(DeleteFileAsync));
        }
        catch (Exception ex)
        {
            var logSource = new LogSource(nameof(FileStorageService), nameof(DeleteFileAsync));
            _logger.Error("Failed to delete file from {FilePath}", ex, logSource, filePath);
            throw new FileStorageException(nameof(FileStorageService), nameof(DeleteFileAsync), "File deletion failed");
        }
    }

    public Task<string> GenerateDownloadUrlAsync(string filePath, TimeSpan expiresIn)
    {
        var logSource = new LogSource(nameof(FileStorageService), nameof(GenerateDownloadUrlAsync));
        return Task.FromResult(filePath);
    }
}
