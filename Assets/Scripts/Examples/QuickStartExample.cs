using UnityEngine;

/// <summary>
/// 快速开始示例脚本
/// 演示如何使用核心功能
/// </summary>
public class QuickStartExample : MonoBehaviour
{
    /// <summary>
    /// 示例：初始化桌面宠物
    /// </summary>
    void Start()
    {
        // 1. 获取宠物管理器
        var petManager = PetManager.Instance;
        
        // 2. 初始化配置
        InitializeConfig();
        
        // 3. 初始化日志
        InitializeLogger();
        
        // 4. 初始化AI服务
        InitializeAIService();
        
        // 5. 设置初始状态
        SetInitialState();
        
        Logger.Log("桌面宠物初始化完成", LogLevel.Info);
    }

    /// <summary>
    /// 初始化配置
    /// </summary>
    private void InitializeConfig()
    {
        var config = ConfigManager.Instance;
        
        // 读取配置
        config.LoadConfig();
        
        // 如果需要修改配置
        // config.SetValue("windowWidth", 600);
        // config.SetValue("windowHeight", 600);
        // config.SaveConfig();
        
        Logger.Log("配置加载完成", LogLevel.Info);
    }

    /// <summary>
    /// 初始化日志系统
    /// </summary>
    private void InitializeLogger()
    {
        Logger.Initialize();
        Logger.Log("日志系统初始化", LogLevel.Info);
    }

    /// <summary>
    /// 初始化AI服务
    /// </summary>
    private void InitializeAIService()
    {
        var aiManager = AiServiceManager.Instance;
        
        // 这里需要实现具体的AI服务
        // 例如：
        // var openAiService = new OpenAiService("your-api-key");
        // aiManager.RegisterService("OpenAI", openAiService, priority: 1);
        
        Logger.Log("AI服务管理器初始化", LogLevel.Info);
    }

    /// <summary>
    /// 设置初始状态
    /// </summary>
    private void SetInitialState()
    {
        var petManager = PetManager.Instance;
        
        // 设置为待机状态
        // petManager.ChangeState(PetStateType.Idle);
        
        Logger.Log("宠物状态设置为待机", LogLevel.Info);
    }

    /// <summary>
    /// 示例：发送AI消息
    /// </summary>
    public async void SendMessageExample()
    {
        var aiManager = AiServiceManager.Instance;
        
        try
        {
            string response = await aiManager.SendMessageAsync("你好，我是桌面宠物！");
            Logger.Log($"AI回复: {response}", LogLevel.Info);
        }
        catch (System.Exception e)
        {
            Logger.Log($"AI调用失败: {e.Message}", LogLevel.Error);
        }
    }

    /// <summary>
    /// 示例：切换宠物状态
    /// </summary>
    public void ChangePetStateExample()
    {
        var petManager = PetManager.Instance;
        
        // 切换到互动状态
        // petManager.ChangeState(PetStateType.Interact);
        
        Logger.Log("宠物状态切换", LogLevel.Info);
    }

    /// <summary>
    /// 示例：播放动画
    /// </summary>
    public void PlayAnimationExample()
    {
        // 获取动画控制器
        var animator = GetComponent<PetAnimationController>();
        if (animator != null)
        {
            // 播放指定动画
            animator.PlayAnimation("Wave");
            Logger.Log("播放挥手动画", LogLevel.Info);
        }
    }

    /// <summary>
    /// 示例：保存配置
    /// </summary>
    public void SaveConfigExample()
    {
        var config = ConfigManager.Instance;
        
        // 修改配置
        config.SetValue("lastOpenTime", System.DateTime.Now.ToString());
        
        // 保存配置
        config.SaveConfig();
        
        Logger.Log("配置已保存", LogLevel.Info);
    }

    /// <summary>
    /// 示例：读取配置
    /// </summary>
    public void LoadConfigExample()
    {
        var config = ConfigManager.Instance;
        
        // 读取配置值
        int windowWidth = config.GetValue<int>("windowWidth", 600);
        int windowHeight = config.GetValue<int>("windowHeight", 600);
        
        Logger.Log($"窗口尺寸: {windowWidth}x{windowHeight}", LogLevel.Info);
    }

    /// <summary>
    /// 清理资源
    /// </summary>
    void OnDestroy()
    {
        Logger.Log("QuickStartExample销毁", LogLevel.Info);
    }
}
