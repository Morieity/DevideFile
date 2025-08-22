using FileClassifier.Domain.Entities;
using FileClassifier.Domain.Services;

namespace FileClassifier.Infrastructure.Services;

/// <summary>
/// 文件分类服务实现
/// </summary>
public class FileClassificationService : IFileClassificationService
{
    private readonly List<ClassificationRule> _rules;

    public FileClassificationService()
    {
        _rules = InitializeClassificationRules();
    }

    public FileCategory ClassifyByExtension(string extension)
    {
        var normalizedExtension = extension.ToLowerInvariant();
        
        foreach (var rule in _rules)
        {
            if (rule.Extensions.Contains(normalizedExtension))
            {
                return rule.Category;
            }
        }

        return FileCategory.Unknown;
    }

    public string GetTargetFolderName(FileCategory category)
    {
        var rule = _rules.FirstOrDefault(r => r.Category == category);
        return rule?.TargetFolderName ?? "其他文件";
    }

    public List<ClassificationRule> GetClassificationRules()
    {
        return _rules.ToList();
    }

    private List<ClassificationRule> InitializeClassificationRules()
    {
        return new List<ClassificationRule>
        {
            new("文档文件", FileCategory.Document, 
                new List<string> { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx", ".odt", ".ods", ".odp", ".rtf" },
                "文档"),
                
            new("图片文件", FileCategory.Image,
                new List<string> { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".tiff", ".tif", ".svg", ".webp", ".ico", ".psd" },
                "图片"),
                
            new("视频文件", FileCategory.Video,
                new List<string> { ".mp4", ".avi", ".mkv", ".mov", ".wmv", ".flv", ".webm", ".m4v", ".mpg", ".mpeg", ".3gp" },
                "视频"),
                
            new("音频文件", FileCategory.Audio,
                new List<string> { ".mp3", ".wav", ".flac", ".aac", ".ogg", ".wma", ".m4a", ".opus", ".aiff" },
                "音频"),
                
            new("压缩文件", FileCategory.Archive,
                new List<string> { ".zip", ".rar", ".7z", ".tar", ".gz", ".bz2", ".xz", ".tar.gz", ".tar.bz2", ".tar.xz" },
                "压缩包"),
                
            new("代码文件", FileCategory.Code,
                new List<string> { ".cs", ".js", ".ts", ".html", ".css", ".scss", ".sass", ".less", ".py", ".java", ".cpp", ".c", ".h", ".php", ".rb", ".go", ".rs", ".swift", ".kt", ".dart", ".vue", ".jsx", ".tsx" },
                "代码"),
                
            new("可执行文件", FileCategory.Executable,
                new List<string> { ".exe", ".msi", ".dmg", ".pkg", ".deb", ".rpm", ".appimage", ".app" },
                "可执行文件"),
                
            new("字体文件", FileCategory.Font,
                new List<string> { ".ttf", ".otf", ".woff", ".woff2", ".eot" },
                "字体"),
                
            new("文本文件", FileCategory.Text,
                new List<string> { ".txt", ".md", ".markdown", ".log", ".csv", ".json", ".xml", ".yaml", ".yml", ".ini", ".cfg", ".conf" },
                "文本"),
                
            new("数据文件", FileCategory.Data,
                new List<string> { ".db", ".sqlite", ".sqlite3", ".mdb", ".accdb", ".sql", ".bak" },
                "数据")
        };
    }
}
