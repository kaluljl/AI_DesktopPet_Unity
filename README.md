# Unity AI桌面宠物项目

## 项目概述

这是一个基于Unity开发的AI桌面宠物应用，实现了桌面悬浮窗、透明背景、AI对话互动等核心功能。

## 技术栈

- **Unity版本**: 2021.3.44f1 或更高版本
- **开发语言**: C#
- **目标平台**: Windows 10/11
- **.NET版本**: .NET Framework 4.x 或 .NET Standard 2.1

## 功能特性

### 已实现功能

1. **窗口透明化**
   - 背景透明剔除
   - 自定义透明度控制
   - ChromaKey透明着色器

2. **窗口控制**
   - 无边框窗口
   - 窗口拖拽
   - 窗口置顶
   - 窗口穿透（可选）

3. **核心架构**
   - AI服务接口设计
   - 动画状态机管理
   - 配置管理系统
   - 日志记录系统

4. **系统优化**
   - 去除Unity启动Logo
   - 快速启动机制

### 待实现功能

- [ ] 3D模型集成
- [ ] AI对话接口实现
- [ ] 语音识别和合成
- [ ] 动画系统完善
- [ ] 触摸交互
- [ ] 场景切换
- [ ] 用户界面

## 项目结构

```
AI_DesktopPet_Unity/
├── Assets/
│   ├── Scripts/
│   │   ├── Core/              # 核心功能
│   │   │   ├── TransparentWindow.cs      # 窗口透明化
│   │   │   ├── WinSetting.cs             # 窗口设置
│   │   │   ├── PInvoke.cs                # Win32 API封装
│   │   │   ├── ClearLogoAni.cs           # 去除Logo
│   │   │   ├── PetManager.cs             # 宠物管理器
│   │   │   └── PetStateMachine.cs        # 状态机
│   │   ├── AI/                # AI相关
│   │   │   ├── IAiService.cs             # AI服务接口
│   │   │   └── AiServiceManager.cs       # AI服务管理器
│   │   ├── Animation/         # 动画控制
│   │   │   └── PetAnimationController.cs # 动画控制器
│   │   ├── UI/                # UI相关
│   │   └── Utils/             # 工具类
│   │       ├── ConfigManager.cs          # 配置管理
│   │       └── Logger.cs                 # 日志工具
│   ├── Resources/
│   │   ├── Animations/        # 动画资源
│   │   ├── Models/            # 模型资源
│   │   └── Shaders/           # 着色器
│   │       └── ChromakeyTransparent.shader
│   └── Scenes/                # 场景文件
├── ProjectSettings/           # Unity项目设置
├── README.md                  # 项目说明
├── SETUP.md                   # 环境搭建指南
└── .gitignore                 # Git忽略文件
```

## 快速开始

### 环境要求

1. **Unity编辑器**
   - 版本：2021.3.44f1 或更高
   - 模块：Windows Build Support

2. **操作系统**
   - Windows 10 或更高版本

3. **开发工具**
   - Visual Studio 2019/2022 或 JetBrains Rider

### 安装步骤

1. 克隆项目
```bash
git clone <repository-url>
cd AI_DesktopPet_Unity
```

2. 使用Unity Hub打开项目

3. 等待Unity导入和编译完成

### 配置说明

#### 1. 窗口设置

在场景中找到`WinSetting`脚本并配置：

- **strProduct**: 项目名称，必须与Build Settings中的Product Name一致
- **WinStyle**: 窗口样式（置顶/透明/穿透）
- **ResWidth/ResHeight**: 窗口大小

#### 2. 透明化设置

1. 在主相机上添加`TransparentWindow`脚本
2. 设置相机的Clear Flags为Solid Color
3. 设置Background颜色为黑色，Alpha为0
4. 创建使用ChromakeyTransparent着色器的材质球
5. 将材质球赋值给TransparentWindow脚本

#### 3. 拖拽功能设置

1. 创建一个全屏Image（锚点设置为Stretch）
2. 设置Image颜色的Alpha为0
3. 添加EventTrigger组件
4. 添加Drag事件，绑定WinSetting.Drag方法

### 打包发布

1. **Player Settings配置**
   - Resolution and Presentation
     - Fullscreen Mode: Windowed
     - Default Screen Width/Height: 600x600
     - Run In Background: 开启
   - Splash Image
     - Show Unity Logo: 关闭

2. **Build Settings**
   - Platform: Windows
   - Architecture: x86_64
   - Development Build: 根据需要选择

3. **打包**
   - File -> Build Settings -> Build
   - 选择输出目录
   - 等待打包完成

## 核心类说明

### TransparentWindow
窗口透明化核心类，通过Win32 API实现背景透明效果。

### WinSetting
窗口设置管理类，支持三种窗口样式：
- WinTop: 置顶
- WinTopAlpha: 置顶+透明
- WinTopAlphaPenetrate: 置顶+透明+穿透

### PInvoke
Win32 API封装类，提供窗口操作相关功能。

### PetManager
宠物管理器，负责协调各模块工作。

### PetStateMachine
状态机实现，管理宠物的行为状态。

### ConfigManager
配置管理器，处理应用配置的读取和保存。

### Logger
日志工具类，提供统一的日志记录功能。

## 开发规范

请参考项目根目录下的以下文档：
- `编码规范.md`: 详细的编码规范
- `编码引入.md`: AI编码引导规则

### 核心原则

1. **代码分层**: UI层、业务逻辑层、数据层严格分离
2. **命名规范**: 
   - 类/接口: PascalCase
   - 方法/属性: PascalCase
   - 私有字段: _camelCase
   - 常量: UPPER_SNAKE_CASE
3. **注释要求**: 所有公共类和方法必须有XML注释
4. **异常处理**: 所有系统API调用必须包裹try-catch
5. **资源管理**: 非托管资源使用using或IDisposable

## 扩展点

### 添加新的AI服务

1. 实现`IAiService`接口
2. 在`PetManager`的`InitializeAI`方法中注册
3. 配置API密钥和参数

### 添加新的宠物形象

1. 将3D模型放入`Assets/Resources/Models/`
2. 配置Animator Controller
3. 更新动画状态映射

### 添加新的动画状态

1. 在`PetAnimationState`枚举中添加新状态
2. 在Animator Controller中创建对应动画
3. 更新`PetAnimationController`的状态切换逻辑

## 常见问题

### Q: 打包后窗口不透明？
A: 检查以下设置：
- 相机Background的Alpha是否为0
- ChromakeyTransparent材质球是否正确配置
- strProduct名称是否与Build Settings中的Product Name一致

### Q: 窗口无法拖拽？
A: 检查：
- EventTrigger是否正确配置
- Image是否覆盖全屏
- Drag事件是否绑定到WinSetting.Drag

### Q: 日志文件在哪里？
A: 日志文件位于：`%AppData%\..\LocalLow\<CompanyName>\<ProductName>\Logs\`

## 性能优化建议

1. **内存管理**
   - 使用对象池管理频繁创建的对象
   - 及时释放不用的资源

2. **渲染优化**
   - 控制帧率（默认60fps）
   - 使用Level of Detail (LOD)

3. **AI请求优化**
   - 设置合理的超时时间
   - 实现请求队列和限流

## 版本历史

### V1.0.0 (当前版本)
- 基础框架搭建
- 窗口透明化功能
- 核心架构设计
- 日志和配置系统

## 贡献指南

1. Fork项目
2. 创建特性分支
3. 提交变更
4. 推送到分支
5. 创建Pull Request

## 许可证

本项目仅供学习和研究使用。

## 联系方式

如有问题，请提交Issue或联系项目维护者。

## 致谢

- Unity Technologies
- 参考文章：[Unity3D开发AI桌面精灵/宠物系列](https://blog.csdn.net/weixin_44328367/article/details/146257601)
