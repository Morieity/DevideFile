# 文件分类工具

一个基于整洁架构（Clean Architecture）设计的 C# .NET 8.0 文件分类应用程序，可以自动将文件按类型分类到不同的文件夹中。

## 🏗️ 架构设计

本项目遵循整洁架构原则，分为以下几层：

```
FileClassifier/
├── src/
│   ├── FileClassifier.Domain/          # 领域层 - 业务实体和接口
│   ├── FileClassifier.Application/     # 应用层 - 用例和应用服务
│   ├── FileClassifier.Infrastructure/  # 基础设施层 - 数据访问和外部服务
│   └── FileClassifier.ConsoleApp/      # 表示层 - 控制台应用程序
├── tests/
│   └── FileClassifier.Tests/           # 单元测试
└── FileClassifier.sln                  # 解决方案文件
```

### 📦 各层职责

- **Domain（领域层）**：包含业务实体、枚举、领域服务接口和仓储接口
- **Application（应用层）**：包含应用服务、DTO 和用例实现
- **Infrastructure（基础设施层）**：包含数据访问、文件系统操作的具体实现
- **ConsoleApp（表示层）**：用户界面，处理用户输入和输出

## 🚀 功能特性

- ✅ 支持多种文件类型自动分类
- ✅ 可预览分类结果，无需实际移动文件
- ✅ 支持包含或排除子目录
- ✅ 自动创建分类文件夹
- ✅ 处理文件名冲突（自动重命名）
- ✅ 详细的操作日志
- ✅ 完整的单元测试覆盖

## 📝 支持的文件类型

| 分类 | 文件扩展名 | 目标文件夹 |
|------|------------|------------|
| 文档 | .pdf, .doc, .docx, .xls, .xlsx, .ppt, .pptx 等 | 文档 |
| 图片 | .jpg, .jpeg, .png, .gif, .bmp, .svg, .webp 等 | 图片 |
| 视频 | .mp4, .avi, .mkv, .mov, .wmv, .flv 等 | 视频 |
| 音频 | .mp3, .wav, .flac, .aac, .ogg, .wma 等 | 音频 |
| 压缩包 | .zip, .rar, .7z, .tar, .gz, .bz2 等 | 压缩包 |
| 代码 | .cs, .js, .ts, .html, .css, .py, .java 等 | 代码 |
| 可执行文件 | .exe, .msi, .dmg, .pkg, .deb 等 | 可执行文件 |
| 字体 | .ttf, .otf, .woff, .woff2 等 | 字体 |
| 文本 | .txt, .md, .log, .csv, .json, .xml 等 | 文本 |
| 数据 | .db, .sqlite, .sql, .bak 等 | 数据 |

## 🛠️ 技术栈

- **.NET 8.0**
- **C# 12**
- **Microsoft.Extensions.DependencyInjection** - 依赖注入
- **Microsoft.Extensions.Logging** - 日志记录
- **Microsoft.Extensions.Hosting** - 主机服务
- **xUnit** - 单元测试框架
- **Moq** - 模拟对象框架

## 📋 系统要求

- .NET 8.0 Runtime 或 SDK
- Windows 10/11, macOS, 或 Linux

## 🔧 构建和运行

### 克隆仓库
```bash
git clone <repository-url>
cd FileClassifier
```

### 构建解决方案
```bash
dotnet build
```

### 运行应用程序
```bash
dotnet run --project src/FileClassifier.ConsoleApp
```

### 运行测试
```bash
dotnet test
```

## 📖 使用说明

1. **启动应用程序**
   ```bash
   dotnet run --project src/FileClassifier.ConsoleApp
   ```

2. **选择操作**
   - 选择 `1` 进行文件分类
   - 选择 `2` 预览分类结果
   - 选择 `3` 查看支持的文件类型
   - 选择 `4` 退出程序

3. **输入路径**
   - 输入源文件夹路径（包含要分类的文件）
   - 输入目标文件夹路径（分类后文件的存放位置）

4. **配置选项**
   - 选择是否包含子目录
   - 选择是否创建分类文件夹

## 🧪 测试

项目包含完整的单元测试，覆盖核心业务逻辑：

```bash
# 运行所有测试
dotnet test

# 运行测试并生成覆盖率报告
dotnet test --collect:"XPlat Code Coverage"
```

## 🔗 架构原则

本项目严格遵循整洁架构的依赖规则：

1. **依赖方向**：外层依赖内层，内层不依赖外层
2. **领域层**：不依赖任何其他层，包含核心业务逻辑
3. **应用层**：只依赖领域层，包含应用用例
4. **基础设施层**：实现领域层定义的接口
5. **表示层**：依赖应用层和基础设施层，处理用户交互

## 🤝 贡献

欢迎提交 Issue 和 Pull Request！

## 📄 许可证

本项目采用 MIT 许可证。详见 [LICENSE](LICENSE) 文件。
