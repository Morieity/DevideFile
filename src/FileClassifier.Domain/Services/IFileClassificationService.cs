using FileClassifier.Domain.Entities;

namespace FileClassifier.Domain.Services;

/// <summary>
/// 文件分类领域服务接口
/// </summary>
public interface IFileClassificationService
{
    /// <summary>
    /// 根据文件扩展名分类文件
    /// </summary>
    FileCategory ClassifyByExtension(string extension);
    
    /// <summary>
    /// 获取分类对应的目标文件夹名称
    /// </summary>
    string GetTargetFolderName(FileCategory category);
    
    /// <summary>
    /// 获取所有分类规则
    /// </summary>
    List<ClassificationRule> GetClassificationRules();
}
