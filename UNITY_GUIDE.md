# Unity AI桌面宠物 - Unity使用指南

## 项目概述

本项目是一个完整的Unity AI桌面宠物框架，已配置好所有必要的脚本和配置文件，可以直接在Unity中打开使用。

## 快速开始

### 1. 打开项目

**方法一：使用Unity Hub**
```
1. 打开Unity Hub
2. 点击 "Add" 或 "添加"
3. 选择项目文件夹：AI_DesktopPet_Unity
4. 点击确认
5. 选择Unity版本：2021.3.44f1（或更高版本）
6. 双击项目打开
```

**方法二：直接打开**
```
直接在Unity Hub中定位到 e:\a10\AI_DesktopPet_Unity 文件夹打开
```

### 2. 项目结构

打开项目后，你会看到以下结构：

```
Assets/
├── Scenes/
│   └── MainScene.unity          # 主场景（已配置透明相机）
├── Scripts/
│   ├── Core/                    # 核心脚本
│   ├── AI/                      # AI服务
│   ├── Animation/               # 动画控制
│   ├── Utils/                   # 工具类
│   └── UI/                      # UI脚本（待添加）
└── Resources/
    ├── Shaders/                 # ChromaKey着色器
    ├── Models/                  # 3D模型（待导入）
    └── Animations/              # 动画文件（待导入）
```

## 核心设置说明

### 场景设置（MainScene.unity）

#### 相机配置
主场景已经配置好了透明背景相机：
- **Clear Flags**: Solid Color
- **Background**: (0, 0, 0, 0) - 黑色全透明
- **Culling Mask**: Everything
- **Depth**: -1

这个设置确保窗口背景透明，配合ChromaKey着色器使用。

### 窗口管理脚本

#### 1. TransparentWindow.cs
- **功能**: 实现窗口透明化和背景剔除
- **使用方法**:
  1. 在场景中创建空物体，命名为 "WindowManager"
  2. 添加 TransparentWindow 组件
  3. 创建材质球使用 ChromakeyTransparent 着色器
  4. 将材质球赋值给 Material 字段

#### 2. WinSetting.cs
- **功能**: 窗口样式控制（置顶/透明/穿透）
- **使用方法**:
  1. 添加到 "WindowManager" 物体
  2. 在Inspector中选择窗口样式
  3. 设置窗口大小（推荐600x600）

#### 3. PInvoke.cs
- **功能**: Win32 API封装
- **使用**: 无需手动添加，被其他脚本引用

#### 4. ClearLogoAni.cs
- **功能**: 去除Unity启动Logo
- **使用方法**:
  1. 创建空物体命名为 "LogoClearer"
  2. 添加 ClearLogoAni 组件

### AI服务配置

#### IAiService接口
定义了AI服务的标准接口：
```csharp
public interface IAiService
{
    Task<string> SendMessageAsync(string message);
    bool IsAvailable();
}
```

#### AiServiceManager
- **功能**: AI服务管理和降级处理
- **使用方法**:
  1. 创建空物体命名为 "AiManager"
  2. 添加 AiServiceManager 组件
  3. 实现具体的AI服务（OpenAI/文心一言等）
  4. 注册服务到管理器

### 动画系统

#### PetAnimationController
- **功能**: 宠物动画控制
- **使用方法**:
  1. 导入3D宠物模型
  2. 创建Animator Controller
  3. 将 PetAnimationController 添加到宠物物体
  4. 配置动画状态机

### 配置和日志

#### ConfigManager
- **功能**: 配置文件管理
- **配置文件位置**: `Application.persistentDataPath + "/config.json"`
- **默认配置**:
```json
{
  "windowWidth": 600,
  "windowHeight": 600,
  "aiServiceTimeout": 30,
  "logLevel": "Info"
}
```

#### Logger
- **功能**: 统一日志系统
- **日志位置**: `Application.persistentDataPath + "/Logs/"`
- **日志级别**: Debug, Info, Warning, Error

## 场景搭建步骤

### 步骤1: 基础场景配置

1. **打开MainScene**
   - File -> Open Scene -> Assets/Scenes/MainScene.unity

2. **相机已配置好**，无需修改

### 步骤2: 创建窗口管理器

```
1. 创建空物体: GameObject -> Create Empty
2. 命名为 "WindowManager"
3. 添加组件:
   - TransparentWindow
   - WinSetting
   - ClearLogoAni
```

### 步骤3: 创建ChromaKey材质

```
1. 在Project窗口右键: Create -> Material
2. 命名为 "ChromaKeyMaterial"
3. Shader选择: Custom/ChromakeyTransparent
4. 设置Transparent Colour Key为黑色 (0,0,0)
5. 将材质拖到WindowManager的TransparentWindow组件的Material字段
```

### 步骤4: 创建拖拽UI

```
1. 创建Canvas: GameObject -> UI -> Canvas
2. Canvas Scaler设置为Scale With Screen Size
3. 在Canvas下创建Image
4. Image设置:
   - 拉伸到全屏
   - Color设置为完全透明 (0,0,0,0)
5. 添加EventTrigger组件
6. 添加Drag事件，绑定到WinSetting.Drag()方法
```

### 步骤5: 导入宠物模型

```
1. 将3D模型拖入Assets/Resources/Models/
2. 创建Animator Controller在Assets/Resources/Animations/
3. 配置动画状态机
4. 将模型拖入场景
5. 添加PetAnimationController组件
```

### 步骤6: 添加宠物管理器

```
1. 创建空物体: "PetManager"
2. 添加PetManager组件
3. 添加PetStateMachine组件
4. 在Inspector中配置引用
```

### 步骤7: 配置AI服务

```
1. 创建空物体: "AiServiceManager"
2. 添加AiServiceManager组件
3. 实现具体的AI服务类（继承IAiService）
4. 在代码中注册服务
```

## 打包发布

### Build Settings配置

```
1. File -> Build Settings
2. 添加场景: Add Open Scenes
3. 平台选择: PC, Mac & Linux Standalone
4. Target Platform: Windows
5. Architecture: x86_64
```

### Player Settings配置

重要设置已在ProjectSettings中配置：
- ✅ Product Name: AI_DesktopPet
- ✅ Company Name: AIDesktopPet
- ✅ Default Icon: (待添加)
- ✅ Resolution: 600x600（推荐）
- ✅ Fullscreen Mode: Windowed
- ✅ Resizable Window: 关闭
- ✅ Display Resolution Dialog: Disabled
- ✅ Splash Screen: 已关闭Logo

### 打包步骤

```
1. File -> Build Settings
2. 点击 "Build"
3. 选择输出文件夹
4. 等待打包完成
5. 运行生成的.exe文件测试
```

## 测试清单

### 功能测试
- [ ] 窗口透明化正常
- [ ] 窗口无边框
- [ ] 可以拖拽窗口
- [ ] 窗口置顶功能
- [ ] 无Unity Logo
- [ ] 宠物模型正常显示
- [ ] 动画播放流畅
- [ ] AI对话功能正常
- [ ] 配置文件读写正常
- [ ] 日志记录正常

### 性能测试
- [ ] CPU占用率 < 5%（待机状态）
- [ ] 内存占用 < 200MB
- [ ] 帧率稳定在60FPS

## 常见问题

### Q1: Unity无法打开项目？
**A**: 确保Unity版本为2021.3.44f1或更高版本

### Q2: 窗口不透明？
**A**: 检查以下几点：
1. 相机Background是否设置为黑色透明
2. ChromaKey材质是否正确赋值
3. TransparentWindow组件是否添加
4. 是否在Build后运行（编辑器中看不到透明效果）

### Q3: 无法拖拽窗口？
**A**: 
1. 检查UI Canvas是否创建
2. EventTrigger是否正确绑定
3. WinSetting.Drag()方法是否调用

### Q4: 找不到配置文件？
**A**: 配置文件在：
- Windows: `C:\Users\<用户名>\AppData\LocalLow\AIDesktopPet\AI_DesktopPet\`

### Q5: 日志在哪里？
**A**: 日志文件在：
- Windows: `C:\Users\<用户名>\AppData\LocalLow\AIDesktopPet\AI_DesktopPet\Logs\`

## 下一步开发

### 立即可做
1. 导入Live2D或3D宠物模型
2. 配置Animator Controller
3. 实现AI对话接口（推荐OpenAI API）

### 后续功能
1. 语音识别和合成
2. 情感系统
3. 任务系统
4. 设置界面
5. 皮肤系统

## 技术支持

- 查看文档: README.md, SETUP.md, ARCHITECTURE.md
- 查看需求: Docs/虚拟人物ai需求文档.md
- 编码规范: Docs/编码规范.md
- 项目总结: PROJECT_SUMMARY.md

## 注意事项

1. **编辑器测试限制**: 窗口透明化只在Build后有效，编辑器中无法看到效果
2. **平台限制**: 窗口控制功能仅支持Windows平台
3. **性能优化**: 建议使用中等质量设置，已在QualitySettings中配置
4. **API密钥**: AI服务需要配置API密钥，不要将密钥提交到Git

---

**版本**: V1.0.0  
**更新日期**: 2024-11-19  
**兼容Unity版本**: 2021.3.44f1+
