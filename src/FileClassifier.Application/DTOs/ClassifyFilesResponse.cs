using FileClassifier.Domain.Entities;

namespace FileClassifier.Application.DTOs;

/// <summary>
/// 文件分类响应DTO
/// </summary>
public class ClassifyFilesResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int TotalFiles { get; set; }
    public int ProcessedFiles { get; set; }
    public int FailedFiles { get; set; }
    public List<FileProcessResult> Results { get; set; } = new();
}

/// <summary>
/// 文件处理结果
/// </summary>
public class FileProcessResult
{
    public string OriginalPath { get; set; } = string.Empty;
    public string NewPath { get; set; } = string.Empty;
    public FileCategory Category { get; set; }
    public bool Success { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
}
