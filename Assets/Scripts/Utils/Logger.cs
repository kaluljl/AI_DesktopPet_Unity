using System;
using System.IO;
using UnityEngine;

/// <summary>
/// 日志级别
/// </summary>
public enum LogLevel
{
    Debug,
    Info,
    Warning,
    Error
}

/// <summary>
/// 日志工具类
/// 提供统一的日志记录功能
/// </summary>
public class Logger : MonoBehaviour
{
    private static Logger _instance;
    
    public static Logger Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<Logger>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("Logger");
                    _instance = go.AddComponent<Logger>();
                    DontDestroyOnLoad(go);
                }
            }
            return _instance;
        }
    }

    private string _logDirectory;
    private string _currentLogFile;
    private StreamWriter _logWriter;
    private bool _isInitialized = false;

    private void Awake()
    {
        InitializeLogger();
    }

    private void OnDestroy()
    {
        CloseLogFile();
    }

    /// <summary>
    /// 初始化日志系统
    /// </summary>
    private void InitializeLogger()
    {
        try
        {
            _logDirectory = Path.Combine(Application.persistentDataPath, "Logs");
            
            if (!Directory.Exists(_logDirectory))
            {
                Directory.CreateDirectory(_logDirectory);
            }

            // 清理旧日志文件（保留最近7天）
            CleanOldLogs(7);

            // 创建当前日志文件
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            _currentLogFile = Path.Combine(_logDirectory, $"log_{timestamp}.txt");
            _logWriter = new StreamWriter(_currentLogFile, true);
            _logWriter.AutoFlush = true;

            _isInitialized = true;
            
            Log(LogLevel.Info, "日志系统初始化成功");
        }
        catch (Exception ex)
        {
            Debug.LogError($"日志系统初始化失败: {ex.Message}");
        }
    }

    /// <summary>
    /// 记录日志
    /// </summary>
    /// <param name="level">日志级别</param>
    /// <param name="message">日志消息</param>
    /// <param name="exception">异常对象（可选）</param>
    public static void Log(LogLevel level, string message, Exception exception = null)
    {
        Instance.WriteLog(level, message, exception);
    }

    /// <summary>
    /// 记录调试日志
    /// </summary>
    public static void Debug(string message)
    {
        Log(LogLevel.Debug, message);
    }

    /// <summary>
    /// 记录信息日志
    /// </summary>
    public static void Info(string message)
    {
        Log(LogLevel.Info, message);
    }

    /// <summary>
    /// 记录警告日志
    /// </summary>
    public static void Warning(string message)
    {
        Log(LogLevel.Warning, message);
    }

    /// <summary>
    /// 记录错误日志
    /// </summary>
    public static void Error(string message, Exception exception = null)
    {
        Log(LogLevel.Error, message, exception);
    }

    /// <summary>
    /// 写入日志
    /// </summary>
    private void WriteLog(LogLevel level, string message, Exception exception = null)
    {
        if (!_isInitialized)
        {
            return;
        }

        try
        {
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string logMessage = $"[{timestamp}] [{level}] {message}";

            if (exception != null)
            {
                logMessage += $"\n异常: {exception.Message}\n堆栈: {exception.StackTrace}";
            }

            // 写入文件
            _logWriter?.WriteLine(logMessage);

            // 输出到Unity控制台
            switch (level)
            {
                case LogLevel.Debug:
                case LogLevel.Info:
                    UnityEngine.Debug.Log(logMessage);
                    break;
                case LogLevel.Warning:
                    UnityEngine.Debug.LogWarning(logMessage);
                    break;
                case LogLevel.Error:
                    UnityEngine.Debug.LogError(logMessage);
                    break;
            }
        }
        catch (Exception ex)
        {
            UnityEngine.Debug.LogError($"写入日志失败: {ex.Message}");
        }
    }

    /// <summary>
    /// 清理旧日志文件
    /// </summary>
    private void CleanOldLogs(int keepDays)
    {
        try
        {
            if (!Directory.Exists(_logDirectory))
            {
                return;
            }

            string[] logFiles = Directory.GetFiles(_logDirectory, "log_*.txt");
            DateTime cutoffDate = DateTime.Now.AddDays(-keepDays);

            foreach (string logFile in logFiles)
            {
                FileInfo fileInfo = new FileInfo(logFile);
                if (fileInfo.CreationTime < cutoffDate)
                {
                    File.Delete(logFile);
                    UnityEngine.Debug.Log($"删除旧日志文件: {logFile}");
                }
            }
        }
        catch (Exception ex)
        {
            UnityEngine.Debug.LogError($"清理旧日志失败: {ex.Message}");
        }
    }

    /// <summary>
    /// 关闭日志文件
    /// </summary>
    private void CloseLogFile()
    {
        try
        {
            if (_logWriter != null)
            {
                _logWriter.Close();
                _logWriter.Dispose();
                _logWriter = null;
            }
        }
        catch (Exception ex)
        {
            UnityEngine.Debug.LogError($"关闭日志文件失败: {ex.Message}");
        }
    }
}
