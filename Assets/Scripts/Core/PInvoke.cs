using System;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

/// <summary>
/// Win32 API封装类
/// 提供窗口操作相关的API调用
/// </summary>
public static class PInvoke
{
    private static IntPtr _ptr;

    /// <summary>
    /// 获取Unity窗口句柄
    /// </summary>
    public static IntPtr UnityHWnd
    {
        get
        {
            if (_ptr == null || _ptr == IntPtr.Zero)
            {
                _ptr = GetUnityWindow();
            }
            return _ptr;
        }
    }

    #region 常量定义

    public const ulong WS_MAXIMIZEBOX = 0x00010000L;
    public const ulong WS_DLGFRAME = 0x00400000L;
    public const ulong WS_SIZEBOX = 0x00040000L;
    public const ulong WS_BORDER = 0x00800000L;
    public const ulong WS_CAPTION = 0x00C00000L;
    public const int GWLP_WNDPROC = -4;
    public const int WM_SIZING = 0x214;
    public const int WS_POPUP = 0x800000;
    public const int GWL_STYLE = -16;
    public const uint SWP_SHOWWINDOW = 0x0040;
    public const uint SWP_NOMOVE = 0x0002;
    public const int SW_SHOWMINIMIZED = 2;
    public const string UNITY_WND_CLASSNAME = "UnityWndClass";

    #endregion

    #region Win32 API声明

    [DllImport("user32.dll")]
    public static extern IntPtr CallWindowProc(IntPtr lpPrevWndFunc, IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtr")]
    public static extern IntPtr GetWindowLongPtr(IntPtr hwnd, int nIndex);

    [DllImport("user32.dll", SetLastError = true)]
    public static extern bool GetWindowRect(IntPtr hwnd, ref RECT lpRect);

    [DllImport("user32.dll")]
    public static extern bool GetClientRect(IntPtr hWnd, ref RECT lpRect);

    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtr", CharSet = CharSet.Auto)]
    public static extern IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

    [DllImport("user32.dll")]
    public static extern bool ShowWindow(IntPtr hwnd, int nCmdShow);

    [DllImport("user32.dll")]
    public static extern bool SetWindowPos(IntPtr hWnd, int hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

    [DllImport("user32.dll")]
    private static extern bool EnumThreadWindows(uint dwThreadId, EnumWindowsProc lpEnumFunc, IntPtr lParam);

    private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

    [DllImport("kernel32.dll")]
    private static extern uint GetCurrentThreadId();

    [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern int GetClassName(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

    [DllImport("user32.dll")]
    public static extern bool ReleaseCapture();

    [DllImport("user32.dll")]
    public static extern bool SendMessage(IntPtr hwnd, int wMsg, int wParam, int lParam);

    #endregion

    #region 静态功能方法

    /// <summary>
    /// 最小化窗口
    /// </summary>
    public static void SetMinWindows()
    {
        if (!Application.isEditor)
        {
            ShowWindow(UnityHWnd, SW_SHOWMINIMIZED);
        }
    }

    /// <summary>
    /// 拖动窗口
    /// 通过Win32 API实现窗口拖拽功能
    /// </summary>
    public static void DragWindow()
    {
        ReleaseCapture();
        SendMessage(UnityHWnd, 0xA1, 0x02, 0);
        SendMessage(UnityHWnd, 0x0202, 0, 0);
    }

    /// <summary>
    /// 获取Unity窗口句柄
    /// </summary>
    /// <returns>窗口句柄</returns>
    public static IntPtr GetUnityWindow()
    {
        var unityHWnd = IntPtr.Zero;
        
        EnumThreadWindows(GetCurrentThreadId(), (hWnd, lParam) =>
        {
            var classText = new StringBuilder(UNITY_WND_CLASSNAME.Length + 1);
            GetClassName(hWnd, classText, classText.Capacity);
            
            if (classText.ToString() == UNITY_WND_CLASSNAME)
            {
                unityHWnd = hWnd;
                return false;
            }
            return true;
        }, IntPtr.Zero);
        
        return unityHWnd;
    }

    #endregion

    #region 辅助结构

    /// <summary>
    /// WinAPI RECT定义
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct RECT
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;

        public override string ToString()
        {
            return $"left = {Left}\nright = {Right}\ntop = {Top}\nbottom = {Bottom}";
        }
    }

    #endregion
}
