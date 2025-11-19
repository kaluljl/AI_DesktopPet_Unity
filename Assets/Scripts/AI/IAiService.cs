using System;
using System.Threading.Tasks;

/// <summary>
/// AI服务接口
/// 定义AI对话和交互的标准接口
/// 支持多种AI引擎的策略模式实现
/// </summary>
public interface IAiService
{
    /// <summary>
    /// 发送对话消息
    /// </summary>
    /// <param name="message">用户输入的消息</param>
    /// <returns>AI的回复</returns>
    Task<string> SendMessageAsync(string message);
    
    /// <summary>
    /// 设置AI人设和性格
    /// </summary>
    /// <param name="personality">性格关键词（如：温柔、活泼、高冷等）</param>
    /// <param name="skills">技能标签（如：情感倾听、学习辅导等）</param>
    void SetPersonality(string[] personality, string[] skills);
    
    /// <summary>
    /// 获取AI状态
    /// </summary>
    /// <returns>true表示AI服务可用</returns>
    bool IsAvailable();
    
    /// <summary>
    /// 清除对话历史
    /// </summary>
    void ClearHistory();
}
