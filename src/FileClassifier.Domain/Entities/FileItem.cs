namespace FileClassifier.Domain.Entities;

/// <summary>
/// 文件实体
/// </summary>
public class FileItem
{
    public string FullPath { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Extension { get; set; } = string.Empty;
    public long Size { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
    public FileCategory Category { get; set; }
    
    public FileItem() { }
    
    public FileItem(string fullPath)
    {
        FullPath = fullPath;
        Name = Path.GetFileName(fullPath);
        Extension = Path.GetExtension(fullPath).ToLowerInvariant();
        
        if (File.Exists(fullPath))
        {
            var fileInfo = new FileInfo(fullPath);
            Size = fileInfo.Length;
            CreatedDate = fileInfo.CreationTime;
            ModifiedDate = fileInfo.LastWriteTime;
        }
    }
}
