using System;
using System.Collections.Generic;

namespace TalkingApp.API.TempModels;

public partial class Report
{
    public Guid Id { get; set; }

    public string Title { get; set; } = null!;

    public int Type { get; set; }

    public int Status { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public string? FileName { get; set; }

    public string? FilePath { get; set; }

    public long? FileSizeBytes { get; set; }

    public string? ContentType { get; set; }

    public string? DownloadUrl { get; set; }

    public DateTime? ExpiresAt { get; set; }

    public string? PdfFilePath { get; set; }

    public string? ExcelFilePath { get; set; }

    public Guid RequestedByUserId { get; set; }

    public DateTime RequestedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public string? ErrorMessage { get; set; }

    public string ParametersJson { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public Guid? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }
}
