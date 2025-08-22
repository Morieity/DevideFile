namespace FileClassifier.Domain.Entities;

/// <summary>
/// 分类规则实体
/// </summary>
public class ClassificationRule
{
    public string Name { get; set; } = string.Empty;
    public FileCategory Category { get; set; }
    public List<string> Extensions { get; set; } = new();
    public string TargetFolderName { get; set; } = string.Empty;
    
    public ClassificationRule() { }
    
    public ClassificationRule(string name, FileCategory category, List<string> extensions, string targetFolderName)
    {
        Name = name;
        Category = category;
        Extensions = extensions;
        TargetFolderName = targetFolderName;
    }
}
