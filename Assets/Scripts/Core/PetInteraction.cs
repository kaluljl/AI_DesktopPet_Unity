using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 宠物交互系统
/// 处理鼠标点击、拖拽、悬停等交互
/// </summary>
public class PetInteraction : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler, IDragHandler
{
    [Header("交互设置")]
    [SerializeField] private float clickCooldown = 0.5f;
    [SerializeField] private float doubleClickTime = 0.3f;
    [SerializeField] private bool enableDrag = true;
    [SerializeField] private bool enableHover = true;

    [Header("动画触发")]
    [SerializeField] private string clickAnimationName = "Click";
    [SerializeField] private string hoverAnimationName = "Hover";
    [SerializeField] private string dragAnimationName = "Drag";

    [Header("反馈")]
    [SerializeField] private bool playSound = true;
    [SerializeField] private AudioClip clickSound;
    [SerializeField] private AudioClip hoverSound;

    private float lastClickTime = 0f;
    private int clickCount = 0;
    private bool isHovering = false;
    private bool isDragging = false;
    private Vector3 dragOffset;

    private PetAnimationController animationController;
    private PetManager petManager;
    private AudioSource audioSource;

    void Start()
    {
        Initialize();
    }

    /// <summary>
    /// 初始化
    /// </summary>
    private void Initialize()
    {
        animationController = GetComponent<PetAnimationController>();
        petManager = PetManager.Instance;
        
        // 创建或获取AudioSource
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null && playSound)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }

        Logger.Log("宠物交互系统初始化完成", LogLevel.Info);
    }

    /// <summary>
    /// 鼠标点击事件
    /// </summary>
    public void OnPointerClick(PointerEventData eventData)
    {
        if (Time.time - lastClickTime < clickCooldown)
        {
            return;
        }

        float timeSinceLastClick = Time.time - lastClickTime;
        lastClickTime = Time.time;

        // 检测双击
        if (timeSinceLastClick < doubleClickTime)
        {
            clickCount++;
            if (clickCount >= 2)
            {
                OnDoubleClick(eventData);
                clickCount = 0;
                return;
            }
        }
        else
        {
            clickCount = 1;
        }

        OnSingleClick(eventData);
    }

    /// <summary>
    /// 单击处理
    /// </summary>
    private void OnSingleClick(PointerEventData eventData)
    {
        Logger.Log("宠物被单击", LogLevel.Debug);

        // 播放点击动画
        if (animationController != null && !string.IsNullOrEmpty(clickAnimationName))
        {
            animationController.PlayAnimation(clickAnimationName);
        }

        // 播放声音
        PlaySound(clickSound);

        // 触发宠物反应
        if (petManager != null)
        {
            // 可以触发特定的宠物状态或行为
            // petManager.OnPetClicked();
        }

        // 根据鼠标按键不同处理
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            OnLeftClick();
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            OnRightClick();
        }
    }

    /// <summary>
    /// 双击处理
    /// </summary>
    private void OnDoubleClick(PointerEventData eventData)
    {
        Logger.Log("宠物被双击", LogLevel.Debug);

        // 双击可以触发对话界面
        var dialogueUI = FindObjectOfType<DialogueUI>();
        if (dialogueUI != null)
        {
            dialogueUI.ToggleDialogue();
        }
    }

    /// <summary>
    /// 左键单击
    /// </summary>
    private void OnLeftClick()
    {
        // 播放互动动画
        if (animationController != null)
        {
            string[] interactAnimations = { "Wave", "Happy", "Jump" };
            string randomAnim = interactAnimations[Random.Range(0, interactAnimations.Length)];
            animationController.PlayAnimation(randomAnim);
        }
    }

    /// <summary>
    /// 右键单击
    /// </summary>
    private void OnRightClick()
    {
        // 显示设置菜单
        var settingsUI = FindObjectOfType<SettingsUI>();
        if (settingsUI != null)
        {
            settingsUI.ShowSettings();
        }
    }

    /// <summary>
    /// 鼠标进入
    /// </summary>
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!enableHover || isHovering) return;

        isHovering = true;
        Logger.Log("鼠标悬停在宠物上", LogLevel.Debug);

        // 播放悬停动画
        if (animationController != null && !string.IsNullOrEmpty(hoverAnimationName))
        {
            animationController.PlayAnimation(hoverAnimationName);
        }

        // 播放声音
        PlaySound(hoverSound);

        // 可以改变鼠标光标
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }

    /// <summary>
    /// 鼠标离开
    /// </summary>
    public void OnPointerExit(PointerEventData eventData)
    {
        if (!enableHover || !isHovering) return;

        isHovering = false;
        Logger.Log("鼠标离开宠物", LogLevel.Debug);

        // 恢复默认状态
        if (animationController != null)
        {
            animationController.PlayAnimation("Idle");
        }
    }

    /// <summary>
    /// 拖拽处理
    /// </summary>
    public void OnDrag(PointerEventData eventData)
    {
        if (!enableDrag) return;

        if (!isDragging)
        {
            isDragging = true;
            Logger.Log("开始拖拽宠物", LogLevel.Debug);

            // 播放拖拽动画
            if (animationController != null && !string.IsNullOrEmpty(dragAnimationName))
            {
                animationController.PlayAnimation(dragAnimationName);
            }
        }

        // 使用WinSetting的拖拽功能
        var winSetting = FindObjectOfType<WinSetting>();
        if (winSetting != null)
        {
            winSetting.Drag();
        }
    }

    /// <summary>
    /// 拖拽结束
    /// </summary>
    void Update()
    {
        if (isDragging && !Input.GetMouseButton(0))
        {
            isDragging = false;
            Logger.Log("拖拽结束", LogLevel.Debug);

            // 恢复默认动画
            if (animationController != null)
            {
                animationController.PlayAnimation("Idle");
            }
        }
    }

    /// <summary>
    /// 播放声音
    /// </summary>
    private void PlaySound(AudioClip clip)
    {
        if (playSound && audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    /// <summary>
    /// 启用/禁用拖拽
    /// </summary>
    public void SetDragEnabled(bool enabled)
    {
        enableDrag = enabled;
    }

    /// <summary>
    /// 启用/禁用悬停
    /// </summary>
    public void SetHoverEnabled(bool enabled)
    {
        enableHover = enabled;
    }

    /// <summary>
    /// 设置点击冷却时间
    /// </summary>
    public void SetClickCooldown(float cooldown)
    {
        clickCooldown = Mathf.Max(0f, cooldown);
    }
}
