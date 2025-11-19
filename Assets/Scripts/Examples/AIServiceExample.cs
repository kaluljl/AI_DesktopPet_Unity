using System.Threading.Tasks;
using UnityEngine;

/// <summary>
/// AI服务实现示例
/// 这是一个模板，展示如何实现IAiService接口
/// </summary>
public class AIServiceExample : MonoBehaviour, IAiService
{
    [Header("API配置")]
    [SerializeField] private string apiKey = "your-api-key-here";
    [SerializeField] private string apiEndpoint = "https://api.example.com/v1/chat";
    [SerializeField] private int timeoutSeconds = 30;

    private bool isInitialized = false;

    /// <summary>
    /// 初始化服务
    /// </summary>
    void Start()
    {
        InitializeService();
    }

    /// <summary>
    /// 初始化AI服务
    /// </summary>
    private void InitializeService()
    {
        // TODO: 实现具体的初始化逻辑
        // 例如：验证API密钥、建立连接等
        
        if (!string.IsNullOrEmpty(apiKey) && apiKey != "your-api-key-here")
        {
            isInitialized = true;
            Logger.Log("AI服务初始化成功", LogLevel.Info);
        }
        else
        {
            Logger.Log("AI服务初始化失败：API密钥未配置", LogLevel.Warning);
        }
    }

    /// <summary>
    /// 发送消息到AI服务
    /// </summary>
    /// <param name="message">用户消息</param>
    /// <returns>AI回复</returns>
    public async Task<string> SendMessageAsync(string message)
    {
        if (!IsAvailable())
        {
            throw new System.Exception("AI服务不可用");
        }

        Logger.Log($"发送消息: {message}", LogLevel.Debug);

        try
        {
            // TODO: 实现具体的API调用逻辑
            // 这里是示例代码，需要根据实际API进行修改
            
            // 模拟网络延迟
            await Task.Delay(1000);
            
            // 示例回复（实际应该调用API）
            string response = $"这是一个示例回复。你说: {message}";
            
            Logger.Log($"收到回复: {response}", LogLevel.Debug);
            return response;
        }
        catch (System.Exception e)
        {
            Logger.Log($"AI服务调用失败: {e.Message}", LogLevel.Error);
            throw;
        }
    }

    /// <summary>
    /// 检查服务是否可用
    /// </summary>
    /// <returns>是否可用</returns>
    public bool IsAvailable()
    {
        return isInitialized && !string.IsNullOrEmpty(apiKey);
    }

    /// <summary>
    /// 设置API密钥
    /// </summary>
    public void SetApiKey(string key)
    {
        apiKey = key;
        InitializeService();
    }

    #region 具体API实现示例

    /// <summary>
    /// OpenAI API调用示例
    /// </summary>
    private async Task<string> CallOpenAIAPI(string message)
    {
        // TODO: 实现OpenAI API调用
        // 需要使用UnityWebRequest或HttpClient
        
        /*
        var requestBody = new
        {
            model = "gpt-3.5-turbo",
            messages = new[]
            {
                new { role = "user", content = message }
            }
        };
        
        string jsonBody = JsonUtility.ToJson(requestBody);
        
        using (UnityWebRequest request = UnityWebRequest.Post(apiEndpoint, jsonBody))
        {
            request.SetRequestHeader("Authorization", $"Bearer {apiKey}");
            request.SetRequestHeader("Content-Type", "application/json");
            
            await request.SendWebRequest();
            
            if (request.result == UnityWebRequest.Result.Success)
            {
                // 解析响应
                var response = JsonUtility.FromJson<OpenAIResponse>(request.downloadHandler.text);
                return response.choices[0].message.content;
            }
            else
            {
                throw new System.Exception(request.error);
            }
        }
        */
        
        await Task.Delay(100);
        return "示例回复";
    }

    /// <summary>
    /// 文心一言API调用示例
    /// </summary>
    private async Task<string> CallErnieAPI(string message)
    {
        // TODO: 实现文心一言API调用
        await Task.Delay(100);
        return "示例回复";
    }

    /// <summary>
    /// 讯飞星火API调用示例
    /// </summary>
    private async Task<string> CallSparkAPI(string message)
    {
        // TODO: 实现讯飞星火API调用
        await Task.Delay(100);
        return "示例回复";
    }

    #endregion

    void OnDestroy()
    {
        // 清理资源
        Logger.Log("AI服务已销毁", LogLevel.Info);
    }
}

#region 数据结构示例

/// <summary>
/// OpenAI响应数据结构示例
/// </summary>
[System.Serializable]
public class OpenAIResponse
{
    public Choice[] choices;
}

[System.Serializable]
public class Choice
{
    public Message message;
}

[System.Serializable]
public class Message
{
    public string role;
    public string content;
}

#endregion
