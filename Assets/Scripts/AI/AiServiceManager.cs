using System;
using System.Threading.Tasks;
using UnityEngine;

/// <summary>
/// AI服务管理器
/// 管理AI服务的生命周期和调用
/// 实现降级策略和错误处理
/// </summary>
public class AiServiceManager : MonoBehaviour
{
    private static AiServiceManager _instance;
    
    public static AiServiceManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<AiServiceManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("AiServiceManager");
                    _instance = go.AddComponent<AiServiceManager>();
                    DontDestroyOnLoad(go);
                }
            }
            return _instance;
        }
    }

    private IAiService _aiService;
    private int _requestTimeout = 10000; // 10秒超时
    private string[] _fallbackReplies = new string[]
    {
        "我现在有点卡，稍后再陪你聊吧～",
        "网络好像不太好，让我缓一下～",
        "思考中...请稍等片刻",
        "嗯...让我想想怎么回答你"
    };

    /// <summary>
    /// 初始化AI服务
    /// </summary>
    /// <param name="service">AI服务实现</param>
    public void InitializeService(IAiService service)
    {
        _aiService = service;
        Debug.Log("AI服务初始化完成");
    }

    /// <summary>
    /// 发送消息给AI
    /// 带超时和降级处理
    /// </summary>
    /// <param name="message">用户消息</param>
    /// <returns>AI回复</returns>
    public async Task<string> SendMessageAsync(string message)
    {
        if (_aiService == null || !_aiService.IsAvailable())
        {
            Debug.LogWarning("AI服务不可用，返回降级回复");
            return GetFallbackReply();
        }

        try
        {
            // 创建超时任务
            var messageTask = _aiService.SendMessageAsync(message);
            var timeoutTask = Task.Delay(_requestTimeout);

            // 等待任何一个任务完成
            var completedTask = await Task.WhenAny(messageTask, timeoutTask);

            if (completedTask == timeoutTask)
            {
                Debug.LogWarning("AI请求超时");
                return GetFallbackReply();
            }

            return await messageTask;
        }
        catch (Exception ex)
        {
            Debug.LogError($"AI请求失败: {ex.Message}");
            return GetFallbackReply();
        }
    }

    /// <summary>
    /// 设置AI性格
    /// </summary>
    /// <param name="personality">性格标签</param>
    /// <param name="skills">技能标签</param>
    public void SetPersonality(string[] personality, string[] skills)
    {
        if (_aiService != null)
        {
            _aiService.SetPersonality(personality, skills);
            Debug.Log($"设置AI性格: {string.Join(", ", personality)}");
        }
    }

    /// <summary>
    /// 清除对话历史
    /// </summary>
    public void ClearHistory()
    {
        if (_aiService != null)
        {
            _aiService.ClearHistory();
            Debug.Log("清除AI对话历史");
        }
    }

    /// <summary>
    /// 获取降级回复
    /// </summary>
    /// <returns>随机的降级回复</returns>
    private string GetFallbackReply()
    {
        int index = UnityEngine.Random.Range(0, _fallbackReplies.Length);
        return _fallbackReplies[index];
    }
}
