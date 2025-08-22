using FileClassifier.Domain.Entities;
using FileClassifier.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace FileClassifier.Infrastructure.Repositories;

/// <summary>
/// 文件操作仓储实现
/// </summary>
public class FileRepository : IFileRepository
{
    private readonly ILogger<FileRepository> _logger;

    public FileRepository(ILogger<FileRepository> logger)
    {
        _logger = logger;
    }

    public async Task<List<FileItem>> GetFilesAsync(string directoryPath, bool includeSubdirectories = false)
    {
        var files = new List<FileItem>();
        
        try
        {
            var searchOption = includeSubdirectories ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
            var filePaths = Directory.GetFiles(directoryPath, "*", searchOption);

            await Task.Run(() =>
            {
                foreach (var filePath in filePaths)
                {
                    var fileItem = new FileItem(filePath);
                    files.Add(fileItem);
                }
            });

            _logger.LogInformation($"从目录 {directoryPath} 获取到 {files.Count} 个文件");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"获取目录 {directoryPath} 中的文件时发生错误");
            throw;
        }

        return files;
    }

    public async Task<bool> MoveFileAsync(string sourcePath, string destinationPath)
    {
        try
        {
            await Task.Run(() =>
            {
                File.Move(sourcePath, destinationPath);
            });
            
            _logger.LogDebug($"文件移动成功: {sourcePath} -> {destinationPath}");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"移动文件失败: {sourcePath} -> {destinationPath}");
            return false;
        }
    }

    public async Task<bool> EnsureDirectoryExistsAsync(string directoryPath)
    {
        try
        {
            await Task.Run(() =>
            {
                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                    _logger.LogDebug($"创建目录: {directoryPath}");
                }
            });
            
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"创建目录失败: {directoryPath}");
            return false;
        }
    }

    public bool FileExists(string filePath)
    {
        return File.Exists(filePath);
    }

    public bool DirectoryExists(string directoryPath)
    {
        return Directory.Exists(directoryPath);
    }
}
