# Git 基本使用指南

## 1. Git 安装

### Windows 系统

1. 访问 [Git 官方下载页面](https://git-scm.com/download/win)
2. 下载最新版本的 Git for Windows 安装程序
3. 运行安装程序，按照默认选项安装即可（建议勾选 "Add Git Bash Here" 选项）
4. 安装完成后，打开命令行工具（CMD 或 PowerShell），输入 `git --version` 验证安装

### macOS 系统

1. 使用 Homebrew 安装：
   ```bash
   brew install git
   ```
2. 或使用 Xcode Command Line Tools：
   ```bash
   xcode-select --install
   ```
3. 验证安装：`git --version`

### Linux 系统

1. Ubuntu/Debian：
   ```bash
   sudo apt update
   sudo apt install git
   ```
2. CentOS/RHEL：
   ```bash
   sudo yum install git
   ```
3. 验证安装：`git --version`

## 2. Git 初始配置

安装完成后，需要配置用户名和邮箱：

```bash
git config --global user.name "Your Name"
git config --global user.email "your.email@example.com"
```

查看配置：
```bash
git config --list
```

## 3. Git 基本工作流程

### 初始化仓库

在项目目录中初始化 Git 仓库：

```bash
git init
```

### 查看状态

查看当前仓库状态：

```bash
git status
```

### 暂存文件

将文件添加到暂存区：

```bash
# 添加单个文件
git add filename.cs

# 添加所有文件
git add .

# 添加特定类型文件
git add *.cs
```

### 提交更改

将暂存区的文件提交到本地仓库：

```bash
git commit -m "Commit message"
```

### 查看提交历史

查看提交记录：

```bash
# 查看所有提交
git log

# 查看简洁版提交历史
git log --oneline

# 查看最近 n 次提交
git log -n 5
```

### 查看差异

查看工作区与暂存区的差异：

```bash
git diff
```

查看暂存区与本地仓库的差异：

```bash
git diff --staged
```

### 撤销更改

撤销工作区的更改：

```bash
git checkout -- filename.cs
```

撤销暂存区的更改：

```bash
git reset HEAD filename.cs
```

### 创建分支

创建并切换到新分支：

```bash
git checkout -b new-branch
```

或

```bash
git branch new-branch
git checkout new-branch
```

查看所有分支：

```bash
git branch -a
```

### 合并分支

切换到主分支：

```bash
git checkout main
```

合并分支：

```bash
git merge new-branch
```

### 删除分支

删除本地分支：

```bash
git branch -d new-branch
```

删除远程分支：

```bash
git push origin --delete new-branch
```

## 4. 远程仓库操作

### 关联远程仓库

```bash
git remote add origin https://github.com/yourusername/your-repo.git
```

### 查看远程仓库

```bash
git remote -v
```

### 推送到远程仓库

```bash
# 第一次推送
git push -u origin main

# 后续推送
git push
```

### 从远程仓库拉取

```bash
git pull
```

### 克隆远程仓库

```bash
git clone https://github.com/yourusername/your-repo.git
```

## 5. 本项目 Git 使用示例

### 初始化仓库

```bash
cd c:\Users\HLGF\Documents\trae_projects\learningNET
git init
git config --global user.name "Your Name"
git config --global user.email "your.email@example.com"
```

### 第一次提交

```bash
git add .
git commit -m "Initial commit: Create C# learning project"
```

### 日常开发流程

1. 修改代码
2. 查看更改：`git status`
3. 暂存更改：`git add .`
4. 提交更改：`git commit -m "Add new feature"`
5. 推送到远程（如果有）：`git push`

## 6. Git 常用命令速查表

| 命令 | 功能 |
|------|------|
| `git init` | 初始化 Git 仓库 |
| `git status` | 查看仓库状态 |
| `git add .` | 添加所有文件到暂存区 |
| `git commit -m "msg"` | 提交更改 |
| `git log` | 查看提交历史 |
| `git checkout branch` | 切换分支 |
| `git branch` | 查看分支 |
| `git merge branch` | 合并分支 |
| `git push` | 推送到远程 |
| `git pull` | 从远程拉取 |
| `git clone url` | 克隆远程仓库 |

## 7. 学习资源

- [Git 官方文档](https://git-scm.com/doc)
- [Pro Git 书籍](https://git-scm.com/book/zh/v2)
- [GitHub Git 指南](https://guides.github.com/introduction/git-handbook/)
- [Git 可视化学习](https://learngitbranching.js.org/)

## 8. 注意事项

1. 不要提交编译生成的文件（如 `bin`、`obj` 目录）
2. 不要提交敏感信息（如密码、API 密钥）
3. 使用有意义的提交信息
4. 定期推送代码到远程仓库
5. 合理使用分支管理功能

---

Git 是一个强大的版本控制工具，熟练掌握 Git 对于软件开发非常重要。建议您通过实际操作来加深理解，逐步掌握更高级的 Git 功能。
