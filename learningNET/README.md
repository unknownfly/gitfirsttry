# C# 学习项目

这是一个为 C# 初学者设计的 .NET 控制台应用程序，包含了 C# 语言的核心概念和 .NET 框架的基本使用。

## 目录

- [项目概述](#项目概述)
- [环境搭建](#环境搭建)
- [构建和运行](#构建和运行)
- [代码结构](#代码结构)
- [核心概念](#核心概念)
- [进一步学习](#进一步学习)

## 项目概述

这个项目演示了 C# 语言的以下核心概念：

1. 基本数据类型
2. 控制流语句
3. 数组和集合
4. 面向对象编程（类、继承、封装）

## 环境搭建

### 1. 安装 .NET SDK

要运行这个项目，你需要安装 .NET SDK。请按照以下步骤操作：

1. 访问 [.NET 官方下载页面](https://dotnet.microsoft.com/download)
2. 选择适合你操作系统的 .NET SDK 版本（建议选择 .NET 6.0 或更高版本）
3. 下载并安装 SDK
4. 验证安装是否成功：
   
   ```bash
   dotnet --version
   ```
   
   如果显示版本号，则安装成功。

### 2. 安装开发工具

推荐使用以下开发工具之一：

- [Visual Studio](https://visualstudio.microsoft.com/zh-hans/vs/)：功能完整的 IDE，适合大型项目
- [Visual Studio Code](https://code.visualstudio.com/) + [C# 扩展](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csharp)：轻量级编辑器，适合快速开发

## 构建和运行

### 使用命令行

1. 打开命令行工具（CMD、PowerShell 或 Terminal）
2. 导航到项目目录：
   
   ```bash
   cd c:\Users\HLGF\Documents\trae_projects\learningNET
   ```
   
3. 构建项目：
   
   ```bash
   dotnet build
   ```
   
4. 运行项目：
   
   ```bash
   dotnet run
   ```

### 使用 Visual Studio

1. 打开 Visual Studio
2. 选择 "打开项目或解决方案"
3. 浏览到项目目录，选择 `LearningCSharp.csproj` 文件
4. 点击 "生成" -> "生成解决方案"
5. 点击 "调试" -> "开始执行(不调试)" 或按 `Ctrl+F5`

### 使用 Visual Studio Code

1. 打开 Visual Studio Code
2. 点击 "文件" -> "打开文件夹"，选择项目目录
3. 等待 C# 扩展加载完成
4. 按下 `F5` 或点击 "运行" -> "启动调试"

## 代码结构

### Program.cs

这是项目的主文件，包含了以下主要部分：

- **命名空间**：`LearningCSharp` - 用于组织代码
- **主类**：`Program` - 包含程序入口点
- **主方法**：`Main()` - 程序开始执行的地方
- **演示方法**：
  - `BasicTypesDemo()` - 演示基本数据类型
  - `ControlFlowDemo()` - 演示控制流语句
  - `ArrayAndCollectionDemo()` - 演示数组和集合
  - `ObjectOrientedDemo()` - 演示面向对象编程

### 类定义

- **Person 类**：演示基本的类定义、属性和方法
- **Student 类**：继承自 Person 类，演示继承特性

## 核心概念

### 1. 基本数据类型

C# 支持多种数据类型，包括：

- **整数类型**：`int`、`long`、`short`、`byte`
- **浮点数类型**：`double`、`float`、`decimal`
- **布尔类型**：`bool`
- **字符类型**：`char`
- **字符串类型**：`string`

### 2. 控制流语句

- **条件语句**：`if-else`、`switch`
- **循环语句**：`for`、`while`、`do-while`、`foreach`
- **跳转语句**：`break`、`continue`、`return`

### 3. 数组和集合

- **数组**：固定大小的相同类型元素集合
- **列表**：可变大小的集合（`List<T>`）
- **字典**：键值对集合（`Dictionary<TKey, TValue>`）

### 4. 面向对象编程

- **类**：定义对象的蓝图
- **对象**：类的实例
- **属性**：封装对象的状态
- **方法**：定义对象的行为
- **继承**：允许创建新类，继承现有类的属性和方法
- **封装**：隐藏对象的内部实现，只暴露必要的接口

## 进一步学习

1. **官方文档**：
   - [C# 文档](https://docs.microsoft.com/zh-cn/dotnet/csharp/)
   - [.NET 文档](https://docs.microsoft.com/zh-cn/dotnet/)

2. **推荐书籍**：
   - 《C# 7.0 核心技术指南》
   - 《CLR via C#》
   - 《C# 并发编程经典实例》

3. **在线资源**：
   - [Microsoft Learn](https://docs.microsoft.com/zh-cn/learn/)
   - [Stack Overflow](https://stackoverflow.com/)
   - [GitHub](https://github.com/) - 学习开源 C# 项目

4. **进阶概念**：
   - 异步编程（`async`/`await`）
   - LINQ（语言集成查询）
   - 泛型
   - 委托和事件
   - Lambda 表达式
   - ASP.NET Core Web 开发
   - 数据库操作（Entity Framework Core）

## 项目扩展建议

1. 添加更多数据类型演示，如 `decimal`、`DateTime`
2. 实现更复杂的控制流，如嵌套循环
3. 尝试使用更多集合类型，如 `Queue`、`Stack`
4. 添加更多面向对象特性，如接口、抽象类
5. 实现简单的控制台交互，允许用户输入数据

## 许可证

这个项目是开源的，你可以自由使用和修改。

---

祝你学习愉快！🚀
