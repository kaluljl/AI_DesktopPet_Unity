using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// 宠物动画状态枚举
/// </summary>
public enum PetAnimationState
{
    Idle,       // 待机
    Happy,      // 开心
    Sad,        // 伤心
    Surprised,  // 惊讶
    Angry,      // 生气
    Sleep,      // 睡觉
    Walk,       // 走路
    Custom      // 自定义
}

/// <summary>
/// 宠物动画控制器
/// 管理宠物的动画播放和状态切换
/// </summary>
public class PetAnimationController : MonoBehaviour
{
    [Header("动画配置")]
    [SerializeField]
    private Animator _animator;
    
    [SerializeField]
    private float _animationSpeed = 1.0f;
    
    private PetAnimationState _currentState = PetAnimationState.Idle;
    private Coroutine _currentAnimation;

    #region Unity生命周期

    private void Awake()
    {
        if (_animator == null)
        {
            _animator = GetComponent<Animator>();
        }
    }

    private void Start()
    {
        SetAnimationSpeed(_animationSpeed);
    }

    #endregion

    #region 公开方法

    /// <summary>
    /// 切换动画状态
    /// </summary>
    /// <param name="newState">新状态</param>
    public void ChangeState(PetAnimationState newState)
    {
        if (_currentState == newState)
        {
            return;
        }

        _currentState = newState;
        
        if (_animator != null)
        {
            _animator.SetInteger("State", (int)newState);
            Debug.Log($"切换动画状态: {newState}");
        }
        else
        {
            Debug.LogWarning("Animator组件未设置");
        }
    }

    /// <summary>
    /// 播放特定动画
    /// </summary>
    /// <param name="animationName">动画名称</param>
    /// <param name="duration">播放时长（秒），-1表示循环播放</param>
    public void PlayAnimation(string animationName, float duration = -1f)
    {
        if (_animator == null)
        {
            Debug.LogWarning("Animator组件未设置");
            return;
        }

        // 停止当前动画协程
        if (_currentAnimation != null)
        {
            StopCoroutine(_currentAnimation);
        }

        // 播放动画
        _animator.Play(animationName);

        // 如果指定了时长，自动恢复待机状态
        if (duration > 0)
        {
            _currentAnimation = StartCoroutine(PlayAnimationForDuration(animationName, duration));
        }
    }

    /// <summary>
    /// 设置动画播放速度
    /// </summary>
    /// <param name="speed">速度倍率（1-5倍）</param>
    public void SetAnimationSpeed(float speed)
    {
        _animationSpeed = Mathf.Clamp(speed, 1f, 5f);
        
        if (_animator != null)
        {
            _animator.speed = _animationSpeed;
            Debug.Log($"设置动画速度: {_animationSpeed}x");
        }
    }

    /// <summary>
    /// 触发表情动画
    /// </summary>
    /// <param name="emotion">情绪类型</param>
    public void TriggerEmotion(string emotion)
    {
        if (_animator != null)
        {
            _animator.SetTrigger(emotion);
            Debug.Log($"触发表情: {emotion}");
        }
    }

    /// <summary>
    /// 暂停动画
    /// </summary>
    public void PauseAnimation()
    {
        if (_animator != null)
        {
            _animator.speed = 0;
        }
    }

    /// <summary>
    /// 恢复动画
    /// </summary>
    public void ResumeAnimation()
    {
        if (_animator != null)
        {
            _animator.speed = _animationSpeed;
        }
    }

    /// <summary>
    /// 获取当前动画状态
    /// </summary>
    /// <returns>当前状态</returns>
    public PetAnimationState GetCurrentState()
    {
        return _currentState;
    }

    #endregion

    #region 私有方法

    /// <summary>
    /// 播放指定时长的动画
    /// </summary>
    private IEnumerator PlayAnimationForDuration(string animationName, float duration)
    {
        yield return new WaitForSeconds(duration);
        
        // 恢复待机状态
        ChangeState(PetAnimationState.Idle);
        _currentAnimation = null;
    }

    #endregion
}
