using UnityEngine;
using System;
using System.Runtime.InteropServices;

/// <summary>
/// 窗口样式枚举
/// 定义三种可选的窗口显示样式
/// </summary>
public enum EnumWinStyle
{
    /// <summary>
    /// 置顶
    /// </summary>
    WinTop,
    
    /// <summary>
    /// 置顶并且透明
    /// </summary>
    WinTopAlpha,
    
    /// <summary>
    /// 置顶透明并且可以穿透
    /// </summary>
    WinTopAlphaPenetrate
}

/// <summary>
/// 窗口设置管理类
/// 负责设置窗口样式、大小、位置等属性
/// </summary>
public class WinSetting : MonoBehaviour
{
    #region Win32 API结构和声明

    private struct MARGINS
    {
        public int cxLeftWidth;
        public int cxRightWidth;
        public int cyTopHeight;
        public int cyBottomHeight;
    }

    [DllImport("user32.dll")]
    private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

    [DllImport("user32.dll")]
    private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

    [DllImport("user32.dll")]
    private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll")]
    private static extern int SetWindowPos(IntPtr hWnd, int hWndInsertAfter, int X, int Y, int cx, int cy, int uFlags);

    [DllImport("user32.dll")]
    private static extern int SetLayeredWindowAttributes(IntPtr hwnd, int crKey, int bAlpha, int dwFlags);

    [DllImport("Dwmapi.dll")]
    private static extern uint DwmExtendFrameIntoClientArea(IntPtr hWnd, ref MARGINS margins);

    [DllImport("user32.dll")]
    private static extern int SetWindowLong(IntPtr hWnd, int nIndex, uint dwNewLong);

    #endregion

    #region 常量定义

    private const int WS_POPUP = 0x800000;
    private const int GWL_EXSTYLE = -20;
    private const int GWL_STYLE = -16;
    private const int WS_EX_LAYERED = 0x00080000;
    private const int WS_BORDER = 0x00800000;
    private const int WS_CAPTION = 0x00C00000;
    private const uint WS_VISIBLE = 0x10000000;
    private const int SWP_SHOWWINDOW = 0x0040;
    private const int LWA_COLORKEY = 0x00000001;
    private const int LWA_ALPHA = 0x00000002;
    private const int WS_EX_TRANSPARENT = 0x20;

    #endregion

    #region 公开字段

    [Header("窗口配置")]
    [Tooltip("项目名称，需与Build Settings中的Product Name一致")]
    public string strProduct = "AI_DesktopPet";
    
    [Tooltip("窗口显示样式")]
    public EnumWinStyle WinStyle = EnumWinStyle.WinTopAlpha;
    
    [Tooltip("窗口宽度")]
    public int ResWidth = 600;
    
    [Tooltip("窗口高度")]
    public int ResHeight = 600;

    #endregion

    #region 私有字段

    private int _currentX;
    private int _currentY;
    private bool _isAlpha;
    private bool _isAlphaPenetrate;

    #endregion

    #region Unity生命周期

    /// <summary>
    /// 初始化，延迟调用SetScreen方法
    /// 延迟0.2秒是为了确保窗口已完全创建
    /// </summary>
    private void Awake()
    {
        Invoke(nameof(SetScreen), 0.2f);
    }

    #endregion

    #region 私有方法

    /// <summary>
    /// 设置窗口属性
    /// 根据配置设置窗口样式、大小和位置
    /// </summary>
    private void SetScreen()
    {
        // 计算窗口初始位置（屏幕中心偏右）
        _currentX = Screen.width / 2 + 300;
        _currentY = Screen.height / 2;
        Screen.fullScreen = false;

#if UNITY_EDITOR
        Debug.Log("编辑模式不更改窗体");
#else
        try
        {
            // 根据窗口样式设置透明和穿透属性
            switch (WinStyle)
            {
                case EnumWinStyle.WinTop:
                    _isAlpha = false;
                    _isAlphaPenetrate = false;
                    break;
                case EnumWinStyle.WinTopAlpha:
                    _isAlpha = true;
                    _isAlphaPenetrate = false;
                    break;
                case EnumWinStyle.WinTopAlphaPenetrate:
                    _isAlpha = true;
                    _isAlphaPenetrate = true;
                    break;
            }

            IntPtr hwnd = FindWindow(null, strProduct);
            
            if (hwnd == IntPtr.Zero)
            {
                Debug.LogError($"无法找到窗口: {strProduct}");
                return;
            }

            if (_isAlpha)
            {
                // 设置透明窗口
                SetWindowLong(hwnd, GWL_EXSTYLE, WS_EX_LAYERED);
                int intExTemp = GetWindowLong(hwnd, GWL_EXSTYLE);
                
                if (_isAlphaPenetrate)
                {
                    // 设置可穿透
                    SetWindowLong(hwnd, GWL_EXSTYLE, intExTemp | WS_EX_TRANSPARENT | WS_EX_LAYERED);
                }
                
                SetWindowPos(hwnd, -1, _currentX, _currentY, ResWidth, ResHeight, SWP_SHOWWINDOW);
                var margins = new MARGINS() { cxLeftWidth = -1 };
                SetLayeredWindowAttributes(hwnd, 0, 255, 1);
            }
            else
            {
                // 设置无边框窗口
                SetWindowLong(hwnd, GWL_STYLE, GetWindowLong(hwnd, GWL_STYLE) & ~WS_BORDER & ~WS_CAPTION);
                SetWindowPos(hwnd, -1, _currentX, _currentY, ResWidth, ResHeight, SWP_SHOWWINDOW);
            }
            
            Debug.Log($"窗口设置成功: 样式={WinStyle}, 大小={ResWidth}x{ResHeight}");
        }
        catch (Exception ex)
        {
            Debug.LogError($"窗口设置失败: {ex.Message}");
        }
#endif
    }

    #endregion

    #region 公开方法

    /// <summary>
    /// 拖拽窗口
    /// 供UI事件调用，实现窗口拖拽功能
    /// </summary>
    public void Drag()
    {
        PInvoke.DragWindow();
        Debug.Log("拖拽窗口");
    }

    #endregion
}
