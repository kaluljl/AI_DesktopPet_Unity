using UnityEngine;
using System;

/// <summary>
/// 宠物状态枚举
/// </summary>
public enum PetState
{
    Idle,           // 待机
    Interacting,    // 互动中
    Sleeping,       // 睡觉
    Working,        // 工作模式（辅助用户）
    Playing         // 玩耍
}

/// <summary>
/// 宠物状态机
/// 使用状态模式管理宠物行为状态
/// </summary>
public class PetStateMachine : MonoBehaviour
{
    private PetState _currentState = PetState.Idle;
    private IPetState _currentStateHandler;
    
    private PetIdleState _idleState;
    private PetInteractingState _interactingState;
    private PetSleepingState _sleepingState;
    private PetWorkingState _workingState;
    private PetPlayingState _playingState;

    #region Unity生命周期

    private void Awake()
    {
        InitializeStates();
    }

    private void Start()
    {
        ChangeState(PetState.Idle);
    }

    private void Update()
    {
        _currentStateHandler?.OnUpdate();
    }

    #endregion

    #region 私有方法

    /// <summary>
    /// 初始化所有状态
    /// </summary>
    private void InitializeStates()
    {
        _idleState = new PetIdleState(this);
        _interactingState = new PetInteractingState(this);
        _sleepingState = new PetSleepingState(this);
        _workingState = new PetWorkingState(this);
        _playingState = new PetPlayingState(this);
    }

    #endregion

    #region 公开方法

    /// <summary>
    /// 切换状态
    /// </summary>
    /// <param name="newState">新状态</param>
    public void ChangeState(PetState newState)
    {
        if (_currentState == newState)
        {
            return;
        }

        // 退出当前状态
        _currentStateHandler?.OnExit();

        // 切换状态
        _currentState = newState;
        _currentStateHandler = GetStateHandler(newState);

        // 进入新状态
        _currentStateHandler?.OnEnter();

        Logger.Info($"宠物状态切换: {newState}");
    }

    /// <summary>
    /// 获取当前状态
    /// </summary>
    /// <returns>当前状态</returns>
    public PetState GetCurrentState()
    {
        return _currentState;
    }

    #endregion

    #region 状态处理器获取

    /// <summary>
    /// 根据状态类型获取对应的处理器
    /// </summary>
    private IPetState GetStateHandler(PetState state)
    {
        switch (state)
        {
            case PetState.Idle:
                return _idleState;
            case PetState.Interacting:
                return _interactingState;
            case PetState.Sleeping:
                return _sleepingState;
            case PetState.Working:
                return _workingState;
            case PetState.Playing:
                return _playingState;
            default:
                return _idleState;
        }
    }

    #endregion
}

#region 状态接口和实现

/// <summary>
/// 宠物状态接口
/// </summary>
public interface IPetState
{
    void OnEnter();
    void OnUpdate();
    void OnExit();
}

/// <summary>
/// 待机状态
/// </summary>
public class PetIdleState : IPetState
{
    private PetStateMachine _stateMachine;
    private float _idleTimer;
    private const float AUTO_SLEEP_TIME = 300f; // 5分钟无操作后自动睡觉

    public PetIdleState(PetStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }

    public void OnEnter()
    {
        _idleTimer = 0f;
        Logger.Debug("进入待机状态");
    }

    public void OnUpdate()
    {
        _idleTimer += Time.deltaTime;
        
        if (_idleTimer >= AUTO_SLEEP_TIME)
        {
            _stateMachine.ChangeState(PetState.Sleeping);
        }
    }

    public void OnExit()
    {
        Logger.Debug("退出待机状态");
    }
}

/// <summary>
/// 互动状态
/// </summary>
public class PetInteractingState : IPetState
{
    private PetStateMachine _stateMachine;

    public PetInteractingState(PetStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }

    public void OnEnter()
    {
        Logger.Debug("进入互动状态");
    }

    public void OnUpdate()
    {
        // 互动状态的更新逻辑
    }

    public void OnExit()
    {
        Logger.Debug("退出互动状态");
    }
}

/// <summary>
/// 睡觉状态
/// </summary>
public class PetSleepingState : IPetState
{
    private PetStateMachine _stateMachine;

    public PetSleepingState(PetStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }

    public void OnEnter()
    {
        Logger.Debug("进入睡觉状态");
    }

    public void OnUpdate()
    {
        // 睡觉状态的更新逻辑
    }

    public void OnExit()
    {
        Logger.Debug("退出睡觉状态");
    }
}

/// <summary>
/// 工作状态
/// </summary>
public class PetWorkingState : IPetState
{
    private PetStateMachine _stateMachine;

    public PetWorkingState(PetStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }

    public void OnEnter()
    {
        Logger.Debug("进入工作状态");
    }

    public void OnUpdate()
    {
        // 工作状态的更新逻辑
    }

    public void OnExit()
    {
        Logger.Debug("退出工作状态");
    }
}

/// <summary>
/// 玩耍状态
/// </summary>
public class PetPlayingState : IPetState
{
    private PetStateMachine _stateMachine;

    public PetPlayingState(PetStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }

    public void OnEnter()
    {
        Logger.Debug("进入玩耍状态");
    }

    public void OnUpdate()
    {
        // 玩耍状态的更新逻辑
    }

    public void OnExit()
    {
        Logger.Debug("退出玩耍状态");
    }
}

#endregion
