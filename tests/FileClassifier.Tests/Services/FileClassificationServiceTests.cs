using FileClassifier.Domain.Entities;
using FileClassifier.Infrastructure.Services;
using Xunit;

namespace FileClassifier.Tests.Services;

public class FileClassificationServiceTests
{
    private readonly FileClassificationService _service;

    public FileClassificationServiceTests()
    {
        _service = new FileClassificationService();
    }

    [Theory]
    [InlineData(".pdf", FileCategory.Document)]
    [InlineData(".jpg", FileCategory.Image)]
    [InlineData(".mp4", FileCategory.Video)]
    [InlineData(".mp3", FileCategory.Audio)]
    [InlineData(".zip", FileCategory.Archive)]
    [InlineData(".cs", FileCategory.Code)]
    [InlineData(".exe", FileCategory.Executable)]
    [InlineData(".ttf", FileCategory.Font)]
    [InlineData(".txt", FileCategory.Text)]
    [InlineData(".db", FileCategory.Data)]
    [InlineData(".unknown", FileCategory.Unknown)]
    public void ClassifyByExtension_ShouldReturnCorrectCategory(string extension, FileCategory expectedCategory)
    {
        // Act
        var result = _service.ClassifyByExtension(extension);

        // Assert
        Assert.Equal(expectedCategory, result);
    }

    [Theory]
    [InlineData(".PDF", FileCategory.Document)] // 测试大写
    [InlineData(".JPG", FileCategory.Image)]
    public void ClassifyByExtension_ShouldBeCaseInsensitive(string extension, FileCategory expectedCategory)
    {
        // Act
        var result = _service.ClassifyByExtension(extension);

        // Assert
        Assert.Equal(expectedCategory, result);
    }

    [Fact]
    public void GetTargetFolderName_ShouldReturnCorrectFolderName()
    {
        // Act & Assert
        Assert.Equal("文档", _service.GetTargetFolderName(FileCategory.Document));
        Assert.Equal("图片", _service.GetTargetFolderName(FileCategory.Image));
        Assert.Equal("其他文件", _service.GetTargetFolderName(FileCategory.Unknown));
    }

    [Fact]
    public void GetClassificationRules_ShouldReturnAllRules()
    {
        // Act
        var rules = _service.GetClassificationRules();

        // Assert
        Assert.NotEmpty(rules);
        Assert.Contains(rules, r => r.Category == FileCategory.Document);
        Assert.Contains(rules, r => r.Category == FileCategory.Image);
        Assert.Contains(rules, r => r.Category == FileCategory.Video);
    }
}
