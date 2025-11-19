# Unity AI桌面宠物 - 架构设计文档

## 一、总体架构

本项目采用分层架构设计，主要分为以下几层：

### 1. 表现层 (Presentation Layer)
- UI组件
- 动画控制
- 用户交互

### 2. 业务逻辑层 (Business Logic Layer)
- 宠物管理
- 状态机
- AI服务管理

### 3. 数据层 (Data Layer)
- 配置管理
- 数据持久化
- 缓存管理

### 4. 基础设施层 (Infrastructure Layer)
- 日志系统
- 窗口管理
- 系统API调用

## 二、核心模块

### 1. 窗口管理模块
- **TransparentWindow**: 窗口透明化
- **WinSetting**: 窗口样式设置
- **PInvoke**: Win32 API封装

### 2. 宠物管理模块
- **PetManager**: 宠物总控制器
- **PetStateMachine**: 状态机管理
- **PetAnimationController**: 动画控制

### 3. AI服务模块
- **IAiService**: AI服务接口
- **AiServiceManager**: AI服务管理器

### 4. 工具模块
- **ConfigManager**: 配置管理
- **Logger**: 日志记录

## 三、设计模式

### 1. 单例模式 (Singleton)
用于管理器类，确保全局唯一实例

### 2. 状态模式 (State)
用于宠物行为状态管理

### 3. 策略模式 (Strategy)
用于AI服务接口实现

## 四、数据流

1. 用户输入 -> UI层
2. UI层 -> PetManager
3. PetManager -> AI服务/状态机
4. 结果返回 -> 动画/UI更新

## 五、扩展点

- AI服务接口可扩展
- 动画状态可扩展
- 配置项可扩展
