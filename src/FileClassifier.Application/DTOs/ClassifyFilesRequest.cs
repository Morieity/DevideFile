namespace FileClassifier.Application.DTOs;

/// <summary>
/// 文件分类请求DTO
/// </summary>
public class ClassifyFilesRequest
{
    public string SourceDirectory { get; set; } = string.Empty;
    public string TargetDirectory { get; set; } = string.Empty;
    public bool IncludeSubdirectories { get; set; } = false;
    public bool CreateCategoryFolders { get; set; } = true;
    public bool MoveFiles { get; set; } = true; // true: 移动文件, false: 复制文件
}
