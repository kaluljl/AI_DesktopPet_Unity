using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 设置界面控制器
/// </summary>
public class SettingsUI : MonoBehaviour
{
    [Header("UI面板")]
    [SerializeField] private GameObject settingsPanel;

    [Header("窗口设置")]
    [SerializeField] private Toggle topMostToggle;
    [SerializeField] private Toggle transparentToggle;
    [SerializeField] private Toggle clickThroughToggle;
    [SerializeField] private Slider opacitySlider;
    [SerializeField] private TMP_Text opacityValueText;

    [Header("AI设置")]
    [SerializeField] private TMP_Dropdown aiServiceDropdown;
    [SerializeField] private TMP_InputField apiKeyInputField;
    [SerializeField] private Slider timeoutSlider;
    [SerializeField] private TMP_Text timeoutValueText;

    [Header("日志设置")]
    [SerializeField] private TMP_Dropdown logLevelDropdown;
    [SerializeField] private Toggle enableFileLogToggle;

    [Header("按钮")]
    [SerializeField] private Button saveButton;
    [SerializeField] private Button cancelButton;
    [SerializeField] private Button resetButton;

    private WinSetting winSetting;
    private ConfigManager configManager;

    void Start()
    {
        InitializeUI();
        LoadSettings();
    }

    /// <summary>
    /// 初始化UI
    /// </summary>
    private void InitializeUI()
    {
        winSetting = FindObjectOfType<WinSetting>();
        configManager = ConfigManager.Instance;

        // 绑定按钮事件
        if (saveButton != null)
            saveButton.onClick.AddListener(OnSaveButtonClick);

        if (cancelButton != null)
            cancelButton.onClick.AddListener(OnCancelButtonClick);

        if (resetButton != null)
            resetButton.onClick.AddListener(OnResetButtonClick);

        // 绑定值改变事件
        if (opacitySlider != null)
            opacitySlider.onValueChanged.AddListener(OnOpacityChanged);

        if (timeoutSlider != null)
            timeoutSlider.onValueChanged.AddListener(OnTimeoutChanged);

        // 初始化下拉框
        InitializeDropdowns();

        // 隐藏设置面板
        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        Logger.Log("设置UI初始化完成", LogLevel.Info);
    }

    /// <summary>
    /// 初始化下拉框
    /// </summary>
    private void InitializeDropdowns()
    {
        // AI服务下拉框
        if (aiServiceDropdown != null)
        {
            aiServiceDropdown.ClearOptions();
            aiServiceDropdown.AddOptions(new System.Collections.Generic.List<string>
            {
                "OpenAI",
                "文心一言",
                "讯飞星火",
                "本地模型"
            });
        }

        // 日志级别下拉框
        if (logLevelDropdown != null)
        {
            logLevelDropdown.ClearOptions();
            logLevelDropdown.AddOptions(new System.Collections.Generic.List<string>
            {
                "Debug",
                "Info",
                "Warning",
                "Error"
            });
        }
    }

    /// <summary>
    /// 加载设置
    /// </summary>
    private void LoadSettings()
    {
        if (configManager == null) return;

        // 窗口设置
        if (topMostToggle != null)
            topMostToggle.isOn = configManager.GetValue("topMost", true);

        if (transparentToggle != null)
            transparentToggle.isOn = configManager.GetValue("transparent", true);

        if (clickThroughToggle != null)
            clickThroughToggle.isOn = configManager.GetValue("clickThrough", false);

        if (opacitySlider != null)
        {
            float opacity = configManager.GetValue("opacity", 1f);
            opacitySlider.value = opacity;
            OnOpacityChanged(opacity);
        }

        // AI设置
        if (aiServiceDropdown != null)
        {
            string aiService = configManager.GetValue("aiService", "OpenAI");
            aiServiceDropdown.value = GetAIServiceIndex(aiService);
        }

        if (apiKeyInputField != null)
            apiKeyInputField.text = configManager.GetValue("apiKey", "");

        if (timeoutSlider != null)
        {
            int timeout = configManager.GetValue("aiTimeout", 30);
            timeoutSlider.value = timeout;
            OnTimeoutChanged(timeout);
        }

        // 日志设置
        if (logLevelDropdown != null)
        {
            string logLevel = configManager.GetValue("logLevel", "Info");
            logLevelDropdown.value = GetLogLevelIndex(logLevel);
        }

        if (enableFileLogToggle != null)
            enableFileLogToggle.isOn = configManager.GetValue("enableFileLog", true);
    }

    /// <summary>
    /// 保存设置
    /// </summary>
    private void SaveSettings()
    {
        if (configManager == null) return;

        // 窗口设置
        if (topMostToggle != null)
            configManager.SetValue("topMost", topMostToggle.isOn);

        if (transparentToggle != null)
            configManager.SetValue("transparent", transparentToggle.isOn);

        if (clickThroughToggle != null)
            configManager.SetValue("clickThrough", clickThroughToggle.isOn);

        if (opacitySlider != null)
            configManager.SetValue("opacity", opacitySlider.value);

        // AI设置
        if (aiServiceDropdown != null)
            configManager.SetValue("aiService", GetAIServiceName(aiServiceDropdown.value));

        if (apiKeyInputField != null)
            configManager.SetValue("apiKey", apiKeyInputField.text);

        if (timeoutSlider != null)
            configManager.SetValue("aiTimeout", (int)timeoutSlider.value);

        // 日志设置
        if (logLevelDropdown != null)
            configManager.SetValue("logLevel", GetLogLevelName(logLevelDropdown.value));

        if (enableFileLogToggle != null)
            configManager.SetValue("enableFileLog", enableFileLogToggle.isOn);

        // 保存到文件
        configManager.SaveConfig();

        // 应用窗口设置
        ApplyWindowSettings();

        Logger.Log("设置已保存", LogLevel.Info);
    }

    /// <summary>
    /// 应用窗口设置
    /// </summary>
    private void ApplyWindowSettings()
    {
        if (winSetting == null) return;

        #if !UNITY_EDITOR
        if (topMostToggle != null && topMostToggle.isOn)
            winSetting.SetWindowStyle(WinSetting.WindowStyle.TopMost);
        else if (transparentToggle != null && transparentToggle.isOn)
            winSetting.SetWindowStyle(WinSetting.WindowStyle.Transparent);
        else if (clickThroughToggle != null && clickThroughToggle.isOn)
            winSetting.SetWindowStyle(WinSetting.WindowStyle.ClickThrough);
        #endif
    }

    /// <summary>
    /// 重置为默认设置
    /// </summary>
    private void ResetSettings()
    {
        if (topMostToggle != null) topMostToggle.isOn = true;
        if (transparentToggle != null) transparentToggle.isOn = true;
        if (clickThroughToggle != null) clickThroughToggle.isOn = false;
        if (opacitySlider != null) opacitySlider.value = 1f;
        if (aiServiceDropdown != null) aiServiceDropdown.value = 0;
        if (apiKeyInputField != null) apiKeyInputField.text = "";
        if (timeoutSlider != null) timeoutSlider.value = 30;
        if (logLevelDropdown != null) logLevelDropdown.value = 1;
        if (enableFileLogToggle != null) enableFileLogToggle.isOn = true;

        Logger.Log("设置已重置为默认值", LogLevel.Info);
    }

    /// <summary>
    /// 显示设置面板
    /// </summary>
    public void ShowSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
            LoadSettings();
        }
    }

    /// <summary>
    /// 隐藏设置面板
    /// </summary>
    public void HideSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
    }

    // UI事件处理
    private void OnSaveButtonClick()
    {
        SaveSettings();
        HideSettings();
    }

    private void OnCancelButtonClick()
    {
        HideSettings();
    }

    private void OnResetButtonClick()
    {
        ResetSettings();
    }

    private void OnOpacityChanged(float value)
    {
        if (opacityValueText != null)
        {
            opacityValueText.text = $"{(int)(value * 100)}%";
        }
    }

    private void OnTimeoutChanged(float value)
    {
        if (timeoutValueText != null)
        {
            timeoutValueText.text = $"{(int)value}秒";
        }
    }

    // 辅助方法
    private int GetAIServiceIndex(string serviceName)
    {
        switch (serviceName)
        {
            case "OpenAI": return 0;
            case "文心一言": return 1;
            case "讯飞星火": return 2;
            case "本地模型": return 3;
            default: return 0;
        }
    }

    private string GetAIServiceName(int index)
    {
        string[] names = { "OpenAI", "文心一言", "讯飞星火", "本地模型" };
        return index >= 0 && index < names.Length ? names[index] : "OpenAI";
    }

    private int GetLogLevelIndex(string levelName)
    {
        switch (levelName)
        {
            case "Debug": return 0;
            case "Info": return 1;
            case "Warning": return 2;
            case "Error": return 3;
            default: return 1;
        }
    }

    private string GetLogLevelName(int index)
    {
        string[] names = { "Debug", "Info", "Warning", "Error" };
        return index >= 0 && index < names.Length ? names[index] : "Info";
    }

    void OnDestroy()
    {
        if (saveButton != null)
            saveButton.onClick.RemoveAllListeners();
        if (cancelButton != null)
            cancelButton.onClick.RemoveAllListeners();
        if (resetButton != null)
            resetButton.onClick.RemoveAllListeners();
    }
}
