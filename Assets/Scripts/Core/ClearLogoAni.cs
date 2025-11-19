using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Scripting;

#if !UNITY_EDITOR
/// <summary>
/// 清除Unity启动Logo动画
/// 在启动画面显示之前立即停止，实现快速启动
/// </summary>
[Preserve] // 防止打包时被代码剥离
public class ClearLogoAni : MonoBehaviour
{
    /// <summary>
    /// 在启动画面显示之前执行
    /// 使用RuntimeInitializeOnLoadMethod自动调用，无需挂载到场景对象
    /// </summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
    private static void Run()
    {
        // 使用异步任务立即停止启动画面
        Task.Run(() =>
        {
            SplashScreen.Stop(SplashScreen.StopBehavior.StopImmediate);
        });
    }
}
#endif
