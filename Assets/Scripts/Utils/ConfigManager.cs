using System;
using System.IO;
using UnityEngine;

/// <summary>
/// 配置管理器
/// 负责读取和保存应用配置
/// </summary>
public class ConfigManager : MonoBehaviour
{
    private static ConfigManager _instance;
    
    public static ConfigManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<ConfigManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("ConfigManager");
                    _instance = go.AddComponent<ConfigManager>();
                    DontDestroyOnLoad(go);
                }
            }
            return _instance;
        }
    }

    private string _configPath;
    private AppConfig _config;

    private void Awake()
    {
        _configPath = Path.Combine(Application.persistentDataPath, "config.json");
        LoadConfig();
    }

    /// <summary>
    /// 加载配置文件
    /// </summary>
    public void LoadConfig()
    {
        try
        {
            if (File.Exists(_configPath))
            {
                string json = File.ReadAllText(_configPath);
                _config = JsonUtility.FromJson<AppConfig>(json);
                Debug.Log("配置文件加载成功");
            }
            else
            {
                // 创建默认配置
                _config = new AppConfig();
                SaveConfig();
                Debug.Log("创建默认配置文件");
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"加载配置失败: {ex.Message}");
            _config = new AppConfig();
        }
    }

    /// <summary>
    /// 保存配置文件
    /// </summary>
    public void SaveConfig()
    {
        try
        {
            string json = JsonUtility.ToJson(_config, true);
            File.WriteAllText(_configPath, json);
            Debug.Log($"配置已保存到: {_configPath}");
        }
        catch (Exception ex)
        {
            Debug.LogError($"保存配置失败: {ex.Message}");
        }
    }

    /// <summary>
    /// 获取配置对象
    /// </summary>
    public AppConfig GetConfig()
    {
        return _config;
    }

    /// <summary>
    /// 重置为默认配置
    /// </summary>
    public void ResetToDefault()
    {
        _config = new AppConfig();
        SaveConfig();
        Debug.Log("配置已重置为默认值");
    }
}

/// <summary>
/// 应用配置数据类
/// </summary>
[Serializable]
public class AppConfig
{
    [Header("窗口设置")]
    public int WindowWidth = 600;
    public int WindowHeight = 600;
    public float InitialOpacity = 0.8f;
    public bool IsTopmost = true;

    [Header("AI设置")]
    public string[] Personality = new string[] { "温柔", "活泼", "可爱" };
    public string[] Skills = new string[] { "情感倾听", "趣味互动", "知识问答" };
    public int RequestTimeout = 10;
    public bool EnableAiMemory = true;

    [Header("动画设置")]
    public float AnimationSpeed = 1.0f;
    public int MaxFrameRate = 60;

    [Header("日志设置")]
    public string LogPath = "Logs";
    public bool EnableDebugLog = true;
    public int MaxLogFiles = 7;

    [Header("版本信息")]
    public string Version = "1.0.0";
}
