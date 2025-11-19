# Unity AI桌面宠物 - 环境搭建指南

## 一、开发环境准备

### 1. Unity编辑器安装

#### 下载Unity Hub
1. 访问 [Unity官网](https://unity.com/)
2. 下载并安装Unity Hub

#### 安装Unity编辑器
1. 打开Unity Hub
2. 点击"Installs"标签
3. 点击"Install Editor"
4. 选择版本：**2021.3.44f1 LTS** 或更高版本
5. 勾选以下模块：
   - **Windows Build Support (IL2CPP)**
   - **Visual Studio** (如果没有安装IDE)
   - **Documentation** (推荐)

### 2. IDE配置

#### 选项A: Visual Studio 2022 (推荐)
1. 下载 [Visual Studio 2022 Community](https://visualstudio.microsoft.com/)
2. 安装时选择以下工作负载：
   - **.NET桌面开发**
   - **使用Unity的游戏开发**
3. 在Unity中设置：
   - Edit -> Preferences -> External Tools
   - External Script Editor -> Visual Studio 2022

#### 选项B: JetBrains Rider
1. 下载安装 [Rider](https://www.jetbrains.com/rider/)
2. 安装Unity插件
3. 在Unity中设置External Script Editor为Rider

### 3. 操作系统要求

- **操作系统**: Windows 10 (64位) 或 Windows 11
- **内存**: 8GB RAM 最低，16GB 推荐
- **存储**: 至少10GB可用空间
- **.NET Framework**: 4.x 或更高

## 二、项目初始化

### 1. 克隆项目

```bash
# 使用Git克隆
git clone <repository-url>
cd AI_DesktopPet_Unity

# 或者直接下载ZIP并解压
```

### 2. 使用Unity Hub打开项目

1. 打开Unity Hub
2. 点击"Projects"标签
3. 点击"Add"按钮
4. 选择项目文件夹（AI_DesktopPet_Unity）
5. 双击项目打开

### 3. 等待初始化

首次打开项目时，Unity会执行以下操作：
- 导入所有资源
- 编译脚本
- 生成项目文件

这个过程可能需要5-10分钟，请耐心等待。

## 三、基础配置

### 1. Player Settings配置

打开 Edit -> Project Settings -> Player，进行以下设置：

#### Company Name
- 设置你的公司名称（用于存储路径）

#### Product Name
- 设置为：**AI_DesktopPet**
- 注意：这个名称必须与WinSetting脚本中的strProduct一致

#### Resolution and Presentation
- **Fullscreen Mode**: Windowed
- **Default Screen Width**: 600
- **Default Screen Height**: 600
- **Run In Background**: ✓ 开启
- **Resizable Window**: ✗ 关闭

#### Splash Image
- **Show Splash Screen**: ✗ 关闭
- **Show Unity Logo**: ✗ 关闭

#### Icon
- 设置应用图标（可选）

#### Other Settings
- **Color Space**: Linear（推荐）
- **Auto Graphics API**: ✓
- **Scripting Backend**: IL2CPP（发布时）或 Mono（开发时）
- **Api Compatibility Level**: .NET Framework 或 .NET Standard 2.1

### 2. Quality Settings

打开 Edit -> Project Settings -> Quality：

- **V Sync Count**: Don't Sync
- **Anti Aliasing**: 4x Multi Sampling（根据性能调整）

### 3. Graphics Settings

打开 Edit -> Project Settings -> Graphics：

- 确保有正确的渲染管线设置
- 检查Always Included Shaders包含Custom/ChromakeyTransparent

## 四、场景设置

### 1. 创建主场景

1. 在Assets/Scenes/目录下创建新场景：MainScene
2. 保存场景

### 2. 设置主相机

1. 选中Main Camera
2. 设置相机属性：
   ```
   Clear Flags: Solid Color
   Background: R:0, G:0, B:0, A:0 (黑色透明)
   Culling Mask: Everything
   Projection: Perspective
   ```
3. 添加组件：
   - 添加TransparentWindow脚本
   - 创建并配置ChromakeyTransparent材质球

### 3. 创建管理器对象

在场景中创建以下空对象：

#### PetManager
1. Create Empty GameObject，命名为PetManager
2. 添加PetManager脚本
3. 添加PetStateMachine脚本

#### WindowManager
1. Create Empty GameObject，命名为WindowManager
2. 添加WinSetting脚本
3. 配置参数：
   ```
   strProduct: AI_DesktopPet
   WinStyle: WinTopAlpha
   ResWidth: 600
   ResHeight: 600
   ```

### 4. 创建UI Canvas

1. 右键 -> UI -> Canvas
2. 设置Canvas参数：
   ```
   Render Mode: Screen Space - Overlay
   Pixel Perfect: ✓
   ```
3. 在Canvas下创建Image（用于拖拽）：
   ```
   名称: DragArea
   Anchor: Stretch (全屏)
   Color: R:0, G:0, B:0, A:0 (透明)
   ```
4. 添加EventTrigger组件：
   - Add New Event Type -> Drag
   - 拖拽WindowManager对象
   - 选择WinSetting.Drag方法

## 五、材质和着色器设置

### 1. 创建透明材质

1. 在Assets/Resources/下创建Material
2. 命名为：TransparentMaterial
3. Shader选择：Custom/ChromakeyTransparent
4. 设置参数：
   ```
   Transparent Colour Key: R:0, G:0, B:0, A:0
   Transparency Tolerance: 0.01
   ```

### 2. 应用材质

1. 选中Main Camera上的TransparentWindow脚本
2. 将TransparentMaterial拖拽到Material字段

## 六、测试运行

### 1. 编辑器内测试

1. 点击Unity编辑器的Play按钮
2. 检查Console是否有错误
3. 验证基础功能

**注意**: 
- 窗口透明化效果在编辑器内不会显示
- 需要打包后才能看到完整效果

### 2. 打包测试

1. File -> Build Settings
2. 点击"Add Open Scenes"添加MainScene
3. Platform选择Windows
4. Architecture选择x86_64
5. 点击"Build"
6. 选择输出目录
7. 等待打包完成
8. 运行生成的exe文件

### 3. 验证功能

打包后验证以下功能：
- ✓ 窗口背景透明
- ✓ 无边框显示
- ✓ 可以拖拽窗口
- ✓ 无Unity启动Logo
- ✓ 窗口置顶

## 七、常见问题解决

### 问题1: 编译错误

**现象**: Console显示编译错误

**解决方案**:
1. 检查所有脚本文件是否完整
2. Assets -> Reimport All
3. 重启Unity编辑器

### 问题2: 材质显示为紫色

**现象**: 场景中材质显示为紫色

**解决方案**:
1. 检查Shader文件是否存在
2. 检查Shader名称是否正确
3. Edit -> Project Settings -> Graphics
4. 将Shader添加到Always Included Shaders

### 问题3: 打包后窗口不透明

**现象**: 打包的exe运行时窗口不透明

**解决方案**:
1. 检查strProduct是否与Product Name一致
2. 确认材质球正确配置
3. 检查Player Settings中的Splash Screen是否关闭

### 问题4: 无法拖拽窗口

**现象**: 打包后无法拖拽窗口

**解决方案**:
1. 检查EventTrigger是否正确配置
2. 确认Image覆盖全屏
3. 验证WinSetting.Drag方法绑定

### 问题5: 性能问题

**现象**: 运行卡顿或CPU占用高

**解决方案**:
1. 检查帧率设置：Application.targetFrameRate
2. 优化动画和特效
3. 检查Update方法中的逻辑

## 八、下一步开发

环境搭建完成后，可以进行以下开发：

1. **添加3D模型**
   - 导入宠物模型
   - 配置Animator Controller
   - 设置动画状态机

2. **实现AI服务**
   - 选择AI接口（OpenAI、百度文心一言等）
   - 实现IAiService接口
   - 配置API密钥

3. **完善UI**
   - 设计对话框
   - 添加设置面板
   - 实现通知系统

4. **添加音效**
   - 导入音效资源
   - 实现音频管理器
   - 配置音效触发

## 九、技术支持

如果遇到其他问题：

1. 查看项目README.md
2. 查看Unity Console的错误信息
3. 查看日志文件（位于AppData\LocalLow\CompanyName\ProductName\Logs）
4. 提交Issue到项目仓库

## 十、推荐资源

### 学习资源
- [Unity官方文档](https://docs.unity3d.com/)
- [Unity Learn](https://learn.unity.com/)
- [C#编程指南](https://docs.microsoft.com/zh-cn/dotnet/csharp/)

### 资源网站
- [Unity Asset Store](https://assetstore.unity.com/)
- [Mixamo](https://www.mixamo.com/) - 免费3D角色和动画
- [Freesound](https://freesound.org/) - 免费音效

### 社区
- [Unity中文论坛](https://unity.cn/community)
- [Stack Overflow - Unity3D](https://stackoverflow.com/questions/tagged/unity3d)

---

祝开发顺利！ 🎮
