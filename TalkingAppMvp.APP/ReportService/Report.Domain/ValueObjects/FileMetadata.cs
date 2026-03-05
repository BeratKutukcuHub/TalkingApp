namespace TalkingAppMvp.APP.Report.Domain.ValueObjects;

public class FileMetadata
{
    public string FileName { get; private set; }
    public string FilePath { get; private set; }
    public long FileSizeBytes { get; private set; }
    public string ContentType { get; private set; }
    public string DownloadUrl { get; private set; }
    public DateTime ExpiresAt { get; private set; }

    private FileMetadata() { }

    public FileMetadata(
        string fileName,
        string filePath,
        long fileSizeBytes,
        string contentType,
        string downloadUrl,
        DateTime expiresAt)
    {
        FileName = fileName;
        FilePath = filePath;
        FileSizeBytes = fileSizeBytes;
        ContentType = contentType;
        DownloadUrl = downloadUrl;
        ExpiresAt = expiresAt;
    }

    public override bool Equals(object? obj)
    {
        if (obj is not FileMetadata other)
            return false;

        return FilePath == other.FilePath;
    }

    public override int GetHashCode()
    {
        return FilePath.GetHashCode();
    }
}
