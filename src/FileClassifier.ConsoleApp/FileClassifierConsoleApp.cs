using FileClassifier.Application.DTOs;
using FileClassifier.Application.Services;
using FileClassifier.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace FileClassifier.ConsoleApp;

/// <summary>
/// 控制台应用程序主类
/// </summary>
public class FileClassifierConsoleApp
{
    private readonly IFileClassifierApplicationService _applicationService;
    private readonly ILogger<FileClassifierConsoleApp> _logger;

    public FileClassifierConsoleApp(
        IFileClassifierApplicationService applicationService,
        ILogger<FileClassifierConsoleApp> logger)
    {
        _applicationService = applicationService;
        _logger = logger;
    }

    public async Task RunAsync()
    {
        Console.WriteLine("==========================================");
        Console.WriteLine("      文件分类工具 - Clean Architecture");
        Console.WriteLine("==========================================");
        Console.WriteLine();

        while (true)
        {
            try
            {
                await ShowMainMenuAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "应用程序运行时发生错误");
                Console.WriteLine($"发生错误: {ex.Message}");
                Console.WriteLine("按任意键继续...");
                Console.ReadKey();
            }
        }
    }

    private async Task ShowMainMenuAsync()
    {
        Console.WriteLine("请选择操作:");
        Console.WriteLine("1. 分类文件");
        Console.WriteLine("2. 预览分类结果");
        Console.WriteLine("3. 查看支持的文件类型");
        Console.WriteLine("4. 退出");
        Console.Write("请输入选项 (1-4): ");

        var choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                await ClassifyFilesAsync();
                break;
            case "2":
                await PreviewClassificationAsync();
                break;
            case "3":
                ShowSupportedFileTypes();
                break;
            case "4":
                Console.WriteLine("感谢使用文件分类工具!");
                Environment.Exit(0);
                break;
            default:
                Console.WriteLine("无效选项，请重新选择。");
                break;
        }

        Console.WriteLine();
    }

    private async Task ClassifyFilesAsync()
    {
        Console.WriteLine("\n=== 文件分类 ===");
        
        var request = GetClassificationRequest();
        if (request == null) return;

        Console.WriteLine("\n开始分类文件...");
        var response = await _applicationService.ClassifyFilesAsync(request);

        DisplayResults(response);
    }

    private async Task PreviewClassificationAsync()
    {
        Console.WriteLine("\n=== 预览分类结果 ===");
        
        var request = GetClassificationRequest();
        if (request == null) return;

        Console.WriteLine("\n分析文件分类...");
        var response = await _applicationService.PreviewClassificationAsync(request);

        DisplayResults(response, isPreview: true);
    }

    private ClassifyFilesRequest? GetClassificationRequest()
    {
        // 获取源目录
        Console.Write("请输入源文件夹路径: ");
        var sourceDirectory = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(sourceDirectory))
        {
            Console.WriteLine("源文件夹路径不能为空。");
            return null;
        }

        if (!Directory.Exists(sourceDirectory))
        {
            Console.WriteLine("源文件夹不存在。");
            return null;
        }

        // 获取目标目录
        Console.Write("请输入目标文件夹路径: ");
        var targetDirectory = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(targetDirectory))
        {
            Console.WriteLine("目标文件夹路径不能为空。");
            return null;
        }

        // 询问是否包含子目录
        Console.Write("是否包含子目录? (y/n): ");
        var includeSubdirectoriesInput = Console.ReadLine()?.Trim().ToLowerInvariant();
        var includeSubdirectories = includeSubdirectoriesInput == "y" || includeSubdirectoriesInput == "yes";

        // 询问是否创建分类文件夹
        Console.Write("是否创建分类文件夹? (y/n): ");
        var createCategoryFoldersInput = Console.ReadLine()?.Trim().ToLowerInvariant();
        var createCategoryFolders = createCategoryFoldersInput != "n" && createCategoryFoldersInput != "no";

        return new ClassifyFilesRequest
        {
            SourceDirectory = sourceDirectory,
            TargetDirectory = targetDirectory,
            IncludeSubdirectories = includeSubdirectories,
            CreateCategoryFolders = createCategoryFolders,
            MoveFiles = true
        };
    }

    private void DisplayResults(ClassifyFilesResponse response, bool isPreview = false)
    {
        Console.WriteLine($"\n=== {(isPreview ? "预览" : "分类")}结果 ===");
        Console.WriteLine($"状态: {(response.Success ? "成功" : "失败")}");
        Console.WriteLine($"消息: {response.Message}");
        Console.WriteLine($"总文件数: {response.TotalFiles}");
        Console.WriteLine($"处理成功: {response.ProcessedFiles}");
        Console.WriteLine($"处理失败: {response.FailedFiles}");

        if (response.Results.Any())
        {
            Console.WriteLine("\n详细结果:");
            
            // 按分类分组显示
            var groupedResults = response.Results.GroupBy(r => r.Category);
            
            foreach (var group in groupedResults.OrderBy(g => g.Key.ToString()))
            {
                Console.WriteLine($"\n--- {GetCategoryDisplayName(group.Key)} ({group.Count()} 个文件) ---");
                
                foreach (var result in group.Take(10)) // 只显示前10个文件
                {
                    var status = result.Success ? "✓" : "✗";
                    Console.WriteLine($"  {status} {Path.GetFileName(result.OriginalPath)}");
                    
                    if (!isPreview && result.Success)
                    {
                        Console.WriteLine($"    -> {result.NewPath}");
                    }
                    else if (!result.Success && !string.IsNullOrEmpty(result.ErrorMessage))
                    {
                        Console.WriteLine($"    错误: {result.ErrorMessage}");
                    }
                }
                
                if (group.Count() > 10)
                {
                    Console.WriteLine($"    ... 还有 {group.Count() - 10} 个文件");
                }
            }
        }

        Console.WriteLine("\n按任意键继续...");
        Console.ReadKey();
    }

    private void ShowSupportedFileTypes()
    {
        Console.WriteLine("\n=== 支持的文件类型 ===");
        
        var categories = new Dictionary<FileCategory, (string DisplayName, string[] Extensions)>
        {
            [FileCategory.Document] = ("文档", new[] { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx" }),
            [FileCategory.Image] = ("图片", new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".svg", ".webp" }),
            [FileCategory.Video] = ("视频", new[] { ".mp4", ".avi", ".mkv", ".mov", ".wmv", ".flv", ".webm" }),
            [FileCategory.Audio] = ("音频", new[] { ".mp3", ".wav", ".flac", ".aac", ".ogg", ".wma", ".m4a" }),
            [FileCategory.Archive] = ("压缩包", new[] { ".zip", ".rar", ".7z", ".tar", ".gz", ".bz2" }),
            [FileCategory.Code] = ("代码", new[] { ".cs", ".js", ".ts", ".html", ".css", ".py", ".java", ".cpp" }),
            [FileCategory.Executable] = ("可执行文件", new[] { ".exe", ".msi", ".dmg", ".pkg", ".deb", ".rpm" }),
            [FileCategory.Font] = ("字体", new[] { ".ttf", ".otf", ".woff", ".woff2", ".eot" }),
            [FileCategory.Text] = ("文本", new[] { ".txt", ".md", ".log", ".csv", ".json", ".xml", ".yaml" }),
            [FileCategory.Data] = ("数据", new[] { ".db", ".sqlite", ".sql", ".bak" })
        };

        foreach (var category in categories)
        {
            Console.WriteLine($"\n{category.Value.DisplayName}:");
            Console.WriteLine($"  {string.Join(", ", category.Value.Extensions)}");
        }

        Console.WriteLine("\n注意: 未识别的文件类型将被归类为 '其他文件'");
        Console.WriteLine("\n按任意键继续...");
        Console.ReadKey();
    }

    private string GetCategoryDisplayName(FileCategory category)
    {
        return category switch
        {
            FileCategory.Document => "文档",
            FileCategory.Image => "图片",
            FileCategory.Video => "视频",
            FileCategory.Audio => "音频",
            FileCategory.Archive => "压缩包",
            FileCategory.Code => "代码",
            FileCategory.Executable => "可执行文件",
            FileCategory.Font => "字体",
            FileCategory.Text => "文本",
            FileCategory.Data => "数据",
            _ => "其他文件"
        };
    }
}
