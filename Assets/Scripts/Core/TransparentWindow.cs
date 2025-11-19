using System;
using System.Runtime.InteropServices;
using UnityEngine;

/// <summary>
/// 窗口透明化脚本
/// 实现窗口背景透明和边框剔除效果
/// </summary>
public class TransparentWindow : MonoBehaviour
{
    [SerializeField]
    private Material _material;

    private struct MARGINS
    {
        public int cxLeftWidth;
        public int cxRightWidth;
        public int cyTopHeight;
        public int cyBottomHeight;
    }

    [DllImport("user32.dll")]
    private static extern IntPtr GetActiveWindow();

    [DllImport("user32.dll")]
    private static extern int SetWindowLong(IntPtr hWnd, int nIndex, uint dwNewLong);

    [DllImport("Dwmapi.dll")]
    private static extern uint DwmExtendFrameIntoClientArea(IntPtr hWnd, ref MARGINS margins);

    private const int GWL_STYLE = -16;
    private const uint WS_POPUP = 0x80000000;
    private const uint WS_VISIBLE = 0x10000000;

    /// <summary>
    /// 初始化窗口透明化
    /// 仅在非编辑器模式下生效
    /// </summary>
    private void Start()
    {
#if !UNITY_EDITOR
        try
        {
            var margins = new MARGINS() { cxLeftWidth = -1 };
            var hwnd = GetActiveWindow();
            
            if (hwnd == IntPtr.Zero)
            {
                Debug.LogError("无法获取窗口句柄");
                return;
            }

            SetWindowLong(hwnd, GWL_STYLE, WS_POPUP | WS_VISIBLE);
            DwmExtendFrameIntoClientArea(hwnd, ref margins);
            
            Debug.Log("窗口透明化设置成功");
        }
        catch (Exception ex)
        {
            Debug.LogError($"窗口透明化设置失败: {ex.Message}");
        }
#endif
    }

    /// <summary>
    /// 渲染图像时应用透明化材质
    /// </summary>
    /// <param name="from">源渲染纹理</param>
    /// <param name="to">目标渲染纹理</param>
    private void OnRenderImage(RenderTexture from, RenderTexture to)
    {
        if (_material != null)
        {
            Graphics.Blit(from, to, _material);
        }
        else
        {
            Graphics.Blit(from, to);
            Debug.LogWarning("TransparentWindow: 材质球未设置");
        }
    }
}
