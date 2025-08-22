using FileClassifier.Domain.Entities;

namespace FileClassifier.Domain.Repositories;

/// <summary>
/// 文件操作仓储接口
/// </summary>
public interface IFileRepository
{
    /// <summary>
    /// 获取目录下所有文件
    /// </summary>
    Task<List<FileItem>> GetFilesAsync(string directoryPath, bool includeSubdirectories = false);
    
    /// <summary>
    /// 移动文件到指定目录
    /// </summary>
    Task<bool> MoveFileAsync(string sourcePath, string destinationPath);
    
    /// <summary>
    /// 创建目录（如果不存在）
    /// </summary>
    Task<bool> EnsureDirectoryExistsAsync(string directoryPath);
    
    /// <summary>
    /// 检查文件是否存在
    /// </summary>
    bool FileExists(string filePath);
    
    /// <summary>
    /// 检查目录是否存在
    /// </summary>
    bool DirectoryExists(string directoryPath);
}
