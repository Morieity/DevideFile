using FileClassifier.Application.DTOs;
using FileClassifier.Domain.Entities;
using FileClassifier.Domain.Repositories;
using FileClassifier.Domain.Services;
using Microsoft.Extensions.Logging;

namespace FileClassifier.Application.Services;

/// <summary>
/// 文件分类应用服务实现
/// </summary>
public class FileClassifierApplicationService : IFileClassifierApplicationService
{
    private readonly IFileRepository _fileRepository;
    private readonly IFileClassificationService _classificationService;
    private readonly ILogger<FileClassifierApplicationService> _logger;

    public FileClassifierApplicationService(
        IFileRepository fileRepository,
        IFileClassificationService classificationService,
        ILogger<FileClassifierApplicationService> logger)
    {
        _fileRepository = fileRepository;
        _classificationService = classificationService;
        _logger = logger;
    }

    public async Task<ClassifyFilesResponse> ClassifyFilesAsync(ClassifyFilesRequest request)
    {
        return await ProcessFilesAsync(request, moveFiles: true);
    }

    public async Task<ClassifyFilesResponse> PreviewClassificationAsync(ClassifyFilesRequest request)
    {
        return await ProcessFilesAsync(request, moveFiles: false);
    }

    private async Task<ClassifyFilesResponse> ProcessFilesAsync(ClassifyFilesRequest request, bool moveFiles)
    {
        var response = new ClassifyFilesResponse();
        
        try
        {
            // 验证源目录
            if (!_fileRepository.DirectoryExists(request.SourceDirectory))
            {
                response.Success = false;
                response.Message = $"源目录不存在: {request.SourceDirectory}";
                return response;
            }

            // 获取所有文件
            var files = await _fileRepository.GetFilesAsync(request.SourceDirectory, request.IncludeSubdirectories);
            response.TotalFiles = files.Count;

            _logger.LogInformation($"找到 {files.Count} 个文件需要处理");

            // 处理每个文件
            foreach (var file in files)
            {
                var result = await ProcessSingleFileAsync(file, request, moveFiles);
                response.Results.Add(result);
                
                if (result.Success)
                {
                    response.ProcessedFiles++;
                }
                else
                {
                    response.FailedFiles++;
                }
            }

            response.Success = true;
            response.Message = $"处理完成。成功: {response.ProcessedFiles}, 失败: {response.FailedFiles}";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "处理文件时发生错误");
            response.Success = false;
            response.Message = $"处理文件时发生错误: {ex.Message}";
        }

        return response;
    }

    private async Task<FileProcessResult> ProcessSingleFileAsync(FileItem file, ClassifyFilesRequest request, bool moveFiles)
    {
        var result = new FileProcessResult
        {
            OriginalPath = file.FullPath
        };

        try
        {
            // 分类文件
            var category = _classificationService.ClassifyByExtension(file.Extension);
            result.Category = category;

            // 构建目标路径
            var categoryFolderName = _classificationService.GetTargetFolderName(category);
            var targetDirectory = request.CreateCategoryFolders 
                ? Path.Combine(request.TargetDirectory, categoryFolderName)
                : request.TargetDirectory;

            var targetFilePath = Path.Combine(targetDirectory, file.Name);
            result.NewPath = targetFilePath;

            // 如果只是预览，不实际移动文件
            if (!moveFiles)
            {
                result.Success = true;
                return result;
            }

            // 确保目标目录存在
            await _fileRepository.EnsureDirectoryExistsAsync(targetDirectory);

            // 处理文件名冲突
            targetFilePath = GetUniqueFilePath(targetFilePath);
            result.NewPath = targetFilePath;

            // 移动文件
            var moveSuccess = await _fileRepository.MoveFileAsync(file.FullPath, targetFilePath);
            result.Success = moveSuccess;

            if (moveSuccess)
            {
                _logger.LogInformation($"文件移动成功: {file.FullPath} -> {targetFilePath}");
            }
            else
            {
                result.ErrorMessage = "文件移动失败";
                _logger.LogWarning($"文件移动失败: {file.FullPath}");
            }
        }
        catch (Exception ex)
        {
            result.Success = false;
            result.ErrorMessage = ex.Message;
            _logger.LogError(ex, $"处理文件 {file.FullPath} 时发生错误");
        }

        return result;
    }

    private string GetUniqueFilePath(string originalPath)
    {
        if (!_fileRepository.FileExists(originalPath))
        {
            return originalPath;
        }

        var directory = Path.GetDirectoryName(originalPath) ?? string.Empty;
        var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(originalPath);
        var extension = Path.GetExtension(originalPath);

        var counter = 1;
        string newPath;
        
        do
        {
            var newFileName = $"{fileNameWithoutExtension}_{counter}{extension}";
            newPath = Path.Combine(directory, newFileName);
            counter++;
        }
        while (_fileRepository.FileExists(newPath));

        return newPath;
    }
}
