using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 对话UI控制器
/// 管理与宠物的对话界面
/// </summary>
public class DialogueUI : MonoBehaviour
{
    [Header("UI组件")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private Button sendButton;
    [SerializeField] private TMP_Text chatHistoryText;
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private GameObject loadingIndicator;

    [Header("设置")]
    [SerializeField] private int maxHistoryLines = 50;
    [SerializeField] private float typingSpeed = 0.05f;
    [SerializeField] private bool autoScroll = true;

    private bool isProcessing = false;
    private Coroutine typingCoroutine;

    void Start()
    {
        InitializeUI();
    }

    /// <summary>
    /// 初始化UI
    /// </summary>
    private void InitializeUI()
    {
        if (sendButton != null)
        {
            sendButton.onClick.AddListener(OnSendButtonClick);
        }

        if (inputField != null)
        {
            inputField.onSubmit.AddListener(OnInputSubmit);
        }

        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }

        if (loadingIndicator != null)
        {
            loadingIndicator.SetActive(false);
        }

        Logger.Log("对话UI初始化完成", LogLevel.Info);
    }

    /// <summary>
    /// 显示对话面板
    /// </summary>
    public void ShowDialogue()
    {
        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(true);
            inputField?.ActivateInputField();
        }
    }

    /// <summary>
    /// 隐藏对话面板
    /// </summary>
    public void HideDialogue()
    {
        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }
    }

    /// <summary>
    /// 切换对话面板显示
    /// </summary>
    public void ToggleDialogue()
    {
        if (dialoguePanel != null)
        {
            if (dialoguePanel.activeSelf)
            {
                HideDialogue();
            }
            else
            {
                ShowDialogue();
            }
        }
    }

    /// <summary>
    /// 发送按钮点击事件
    /// </summary>
    private void OnSendButtonClick()
    {
        SendMessage();
    }

    /// <summary>
    /// 输入框提交事件
    /// </summary>
    private void OnInputSubmit(string text)
    {
        SendMessage();
    }

    /// <summary>
    /// 发送消息
    /// </summary>
    private async void SendMessage()
    {
        if (isProcessing || inputField == null || string.IsNullOrWhiteSpace(inputField.text))
        {
            return;
        }

        string userMessage = inputField.text.Trim();
        inputField.text = "";
        inputField.ActivateInputField();

        // 显示用户消息
        AddMessageToHistory("你", userMessage, Color.white);

        // 显示加载指示器
        SetLoading(true);
        isProcessing = true;

        try
        {
            // 调用AI服务
            var aiManager = AiServiceManager.Instance;
            string aiResponse = await aiManager.SendMessageAsync(userMessage);

            // 显示AI回复（打字机效果）
            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
            }
            typingCoroutine = StartCoroutine(TypewriterEffect("宠物", aiResponse, new Color(0.5f, 0.8f, 1f)));
        }
        catch (System.Exception e)
        {
            Logger.Log($"对话失败: {e.Message}", LogLevel.Error);
            AddMessageToHistory("系统", "抱歉，我现在无法回复...", Color.red);
        }
        finally
        {
            SetLoading(false);
            isProcessing = false;
        }
    }

    /// <summary>
    /// 添加消息到历史记录
    /// </summary>
    public void AddMessageToHistory(string sender, string message, Color color)
    {
        if (chatHistoryText == null) return;

        string timestamp = System.DateTime.Now.ToString("HH:mm");
        string colorHex = ColorUtility.ToHtmlStringRGB(color);
        string formattedMessage = $"<color=#{colorHex}>[{timestamp}] {sender}: {message}</color>\n";

        chatHistoryText.text += formattedMessage;

        // 限制历史记录行数
        LimitHistoryLines();

        // 自动滚动到底部
        if (autoScroll)
        {
            StartCoroutine(ScrollToBottom());
        }
    }

    /// <summary>
    /// 打字机效果协程
    /// </summary>
    private IEnumerator TypewriterEffect(string sender, string message, Color color)
    {
        if (chatHistoryText == null) yield break;

        string timestamp = System.DateTime.Now.ToString("HH:mm");
        string colorHex = ColorUtility.ToHtmlStringRGB(color);
        string prefix = $"<color=#{colorHex}>[{timestamp}] {sender}: ";
        string suffix = "</color>\n";

        chatHistoryText.text += prefix;

        foreach (char c in message)
        {
            chatHistoryText.text += c;
            if (autoScroll)
            {
                Canvas.ForceUpdateCanvases();
                scrollRect.verticalNormalizedPosition = 0;
            }
            yield return new WaitForSeconds(typingSpeed);
        }

        chatHistoryText.text += suffix;
        LimitHistoryLines();
    }

    /// <summary>
    /// 限制历史记录行数
    /// </summary>
    private void LimitHistoryLines()
    {
        if (chatHistoryText == null) return;

        string[] lines = chatHistoryText.text.Split('\n');
        if (lines.Length > maxHistoryLines)
        {
            int linesToRemove = lines.Length - maxHistoryLines;
            chatHistoryText.text = string.Join("\n", lines, linesToRemove, maxHistoryLines);
        }
    }

    /// <summary>
    /// 滚动到底部
    /// </summary>
    private IEnumerator ScrollToBottom()
    {
        yield return new WaitForEndOfFrame();
        if (scrollRect != null)
        {
            Canvas.ForceUpdateCanvases();
            scrollRect.verticalNormalizedPosition = 0;
        }
    }

    /// <summary>
    /// 设置加载状态
    /// </summary>
    private void SetLoading(bool loading)
    {
        if (loadingIndicator != null)
        {
            loadingIndicator.SetActive(loading);
        }

        if (sendButton != null)
        {
            sendButton.interactable = !loading;
        }

        if (inputField != null)
        {
            inputField.interactable = !loading;
        }
    }

    /// <summary>
    /// 清空聊天记录
    /// </summary>
    public void ClearHistory()
    {
        if (chatHistoryText != null)
        {
            chatHistoryText.text = "";
        }
    }

    void OnDestroy()
    {
        if (sendButton != null)
        {
            sendButton.onClick.RemoveAllListeners();
        }
    }
}
