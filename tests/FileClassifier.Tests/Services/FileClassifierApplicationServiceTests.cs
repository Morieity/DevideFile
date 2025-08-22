using FileClassifier.Application.DTOs;
using FileClassifier.Application.Services;
using FileClassifier.Domain.Entities;
using FileClassifier.Domain.Repositories;
using FileClassifier.Domain.Services;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace FileClassifier.Tests.Services;

public class FileClassifierApplicationServiceTests
{
    private readonly Mock<IFileRepository> _mockFileRepository;
    private readonly Mock<IFileClassificationService> _mockClassificationService;
    private readonly Mock<ILogger<FileClassifierApplicationService>> _mockLogger;
    private readonly FileClassifierApplicationService _service;

    public FileClassifierApplicationServiceTests()
    {
        _mockFileRepository = new Mock<IFileRepository>();
        _mockClassificationService = new Mock<IFileClassificationService>();
        _mockLogger = new Mock<ILogger<FileClassifierApplicationService>>();
        
        _service = new FileClassifierApplicationService(
            _mockFileRepository.Object,
            _mockClassificationService.Object,
            _mockLogger.Object);
    }

    [Fact]
    public async Task PreviewClassificationAsync_ShouldReturnPreviewWithoutMovingFiles()
    {
        // Arrange
        var request = new ClassifyFilesRequest
        {
            SourceDirectory = @"C:\TestSource",
            TargetDirectory = @"C:\TestTarget",
            IncludeSubdirectories = false,
            CreateCategoryFolders = true
        };

        var testFiles = new List<FileItem>
        {
            new(@"C:\TestSource\test.pdf"),
            new(@"C:\TestSource\image.jpg")
        };

        _mockFileRepository.Setup(x => x.DirectoryExists(request.SourceDirectory))
            .Returns(true);
        _mockFileRepository.Setup(x => x.GetFilesAsync(request.SourceDirectory, false))
            .ReturnsAsync(testFiles);
        _mockClassificationService.Setup(x => x.ClassifyByExtension(".pdf"))
            .Returns(FileCategory.Document);
        _mockClassificationService.Setup(x => x.ClassifyByExtension(".jpg"))
            .Returns(FileCategory.Image);
        _mockClassificationService.Setup(x => x.GetTargetFolderName(FileCategory.Document))
            .Returns("文档");
        _mockClassificationService.Setup(x => x.GetTargetFolderName(FileCategory.Image))
            .Returns("图片");

        // Act
        var result = await _service.PreviewClassificationAsync(request);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(2, result.TotalFiles);
        Assert.Equal(2, result.ProcessedFiles);
        Assert.Equal(0, result.FailedFiles);
        Assert.Equal(2, result.Results.Count);

        // 验证没有调用移动文件的方法
        _mockFileRepository.Verify(x => x.MoveFileAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task ClassifyFilesAsync_ShouldMoveFilesAndReturnResults()
    {
        // Arrange
        var request = new ClassifyFilesRequest
        {
            SourceDirectory = @"C:\TestSource",
            TargetDirectory = @"C:\TestTarget",
            IncludeSubdirectories = false,
            CreateCategoryFolders = true
        };

        var testFiles = new List<FileItem>
        {
            new(@"C:\TestSource\test.pdf")
        };

        _mockFileRepository.Setup(x => x.DirectoryExists(request.SourceDirectory))
            .Returns(true);
        _mockFileRepository.Setup(x => x.GetFilesAsync(request.SourceDirectory, false))
            .ReturnsAsync(testFiles);
        _mockClassificationService.Setup(x => x.ClassifyByExtension(".pdf"))
            .Returns(FileCategory.Document);
        _mockClassificationService.Setup(x => x.GetTargetFolderName(FileCategory.Document))
            .Returns("文档");
        _mockFileRepository.Setup(x => x.EnsureDirectoryExistsAsync(It.IsAny<string>()))
            .ReturnsAsync(true);
        _mockFileRepository.Setup(x => x.FileExists(It.IsAny<string>()))
            .Returns(false);
        _mockFileRepository.Setup(x => x.MoveFileAsync(It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync(true);

        // Act
        var result = await _service.ClassifyFilesAsync(request);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(1, result.TotalFiles);
        Assert.Equal(1, result.ProcessedFiles);
        Assert.Equal(0, result.FailedFiles);

        // 验证调用了移动文件的方法
        _mockFileRepository.Verify(x => x.MoveFileAsync(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
    }

    [Fact]
    public async Task ClassifyFilesAsync_WhenSourceDirectoryNotExists_ShouldReturnFailure()
    {
        // Arrange
        var request = new ClassifyFilesRequest
        {
            SourceDirectory = @"C:\NonExistingDirectory",
            TargetDirectory = @"C:\TestTarget"
        };

        _mockFileRepository.Setup(x => x.DirectoryExists(request.SourceDirectory))
            .Returns(false);

        // Act
        var result = await _service.ClassifyFilesAsync(request);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("源目录不存在", result.Message);
    }
}
