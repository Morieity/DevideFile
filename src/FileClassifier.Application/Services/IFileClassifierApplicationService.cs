using FileClassifier.Application.DTOs;

namespace FileClassifier.Application.Services;

/// <summary>
/// 文件分类应用服务接口
/// </summary>
public interface IFileClassifierApplicationService
{
    /// <summary>
    /// 分类文件到不同文件夹
    /// </summary>
    Task<ClassifyFilesResponse> ClassifyFilesAsync(ClassifyFilesRequest request);
    
    /// <summary>
    /// 预览分类结果（不实际移动文件）
    /// </summary>
    Task<ClassifyFilesResponse> PreviewClassificationAsync(ClassifyFilesRequest request);
}
