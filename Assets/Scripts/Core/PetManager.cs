using System;
using UnityEngine;

/// <summary>
/// 宠物管理器
/// 核心管理类，负责协调各个模块的工作
/// </summary>
public class PetManager : MonoBehaviour
{
    private static PetManager _instance;
    
    public static PetManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<PetManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("PetManager");
                    _instance = go.AddComponent<PetManager>();
                    DontDestroyOnLoad(go);
                }
            }
            return _instance;
        }
    }

    [Header("组件引用")]
    [SerializeField]
    private PetAnimationController _animationController;
    
    [SerializeField]
    private PetStateMachine _stateMachine;

    private AppConfig _config;

    #region Unity生命周期

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        _instance = this;
        DontDestroyOnLoad(gameObject);
        
        InitializeManagers();
    }

    private void Start()
    {
        LoadConfiguration();
        InitializeAI();
    }

    #endregion

    #region 初始化方法

    /// <summary>
    /// 初始化各个管理器
    /// </summary>
    private void InitializeManagers()
    {
        // 确保所有管理器已初始化
        _ = ConfigManager.Instance;
        _ = AiServiceManager.Instance;
        _ = Logger.Instance;

        Logger.Info("PetManager初始化完成");
    }

    /// <summary>
    /// 加载配置
    /// </summary>
    private void LoadConfiguration()
    {
        _config = ConfigManager.Instance.GetConfig();
        
        // 应用配置
        Application.targetFrameRate = _config.MaxFrameRate;
        
        Logger.Info($"配置加载完成 - 版本: {_config.Version}");
    }

    /// <summary>
    /// 初始化AI服务
    /// </summary>
    private void InitializeAI()
    {
        try
        {
            // TODO: 根据配置初始化具体的AI服务实现
            // 示例：AiServiceManager.Instance.InitializeService(new OpenAIService());
            
            AiServiceManager.Instance.SetPersonality(_config.Personality, _config.Skills);
            
            Logger.Info("AI服务初始化完成");
        }
        catch (Exception ex)
        {
            Logger.Error("AI服务初始化失败", ex);
        }
    }

    #endregion

    #region 公开方法

    /// <summary>
    /// 发送消息给宠物
    /// </summary>
    /// <param name="message">用户消息</param>
    public async void SendMessage(string message)
    {
        try
        {
            Logger.Debug($"用户消息: {message}");
            
            // 切换到思考状态
            if (_animationController != null)
            {
                _animationController.TriggerEmotion("Thinking");
            }

            // 发送给AI处理
            string reply = await AiServiceManager.Instance.SendMessageAsync(message);
            
            Logger.Debug($"AI回复: {reply}");
            
            // 根据回复内容触发相应动画
            TriggerEmotionFromReply(reply);
            
            // TODO: 显示回复内容
            OnPetReply?.Invoke(reply);
        }
        catch (Exception ex)
        {
            Logger.Error("发送消息失败", ex);
        }
    }

    /// <summary>
    /// 设置宠物状态
    /// </summary>
    /// <param name="state">新状态</param>
    public void SetPetState(PetState state)
    {
        if (_stateMachine != null)
        {
            _stateMachine.ChangeState(state);
        }
    }

    /// <summary>
    /// 触摸宠物
    /// </summary>
    /// <param name="touchPoint">触摸点（屏幕坐标）</param>
    public void TouchPet(Vector2 touchPoint)
    {
        // TODO: 根据触摸位置触发不同反应
        if (_animationController != null)
        {
            _animationController.TriggerEmotion("Happy");
        }
        
        Logger.Debug($"触摸宠物: {touchPoint}");
    }

    /// <summary>
    /// 清除AI记忆
    /// </summary>
    public void ClearAiMemory()
    {
        AiServiceManager.Instance.ClearHistory();
        Logger.Info("AI记忆已清除");
    }

    #endregion

    #region 私有方法

    /// <summary>
    /// 根据回复内容触发情绪动画
    /// </summary>
    /// <param name="reply">AI回复</param>
    private void TriggerEmotionFromReply(string reply)
    {
        if (_animationController == null)
        {
            return;
        }

        // 简单的情绪分析（实际项目可以接入情感分析API）
        if (reply.Contains("开心") || reply.Contains("哈哈") || reply.Contains("😊"))
        {
            _animationController.TriggerEmotion("Happy");
        }
        else if (reply.Contains("伤心") || reply.Contains("难过") || reply.Contains("😢"))
        {
            _animationController.TriggerEmotion("Sad");
        }
        else if (reply.Contains("惊讶") || reply.Contains("哇") || reply.Contains("😲"))
        {
            _animationController.TriggerEmotion("Surprised");
        }
        else
        {
            _animationController.ChangeState(PetAnimationState.Idle);
        }
    }

    #endregion

    #region 事件

    /// <summary>
    /// 宠物回复事件
    /// </summary>
    public event Action<string> OnPetReply;

    #endregion
}
