using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 事件系统
/// 用于全局事件的发布和订阅
/// </summary>
public class EventSystem : MonoBehaviour
{
    private static EventSystem _instance;
    public static EventSystem Instance
    {
        get
        {
            if (_instance == null)
            {
                GameObject go = new GameObject("EventSystem");
                _instance = go.AddComponent<EventSystem>();
                DontDestroyOnLoad(go);
            }
            return _instance;
        }
    }

    private Dictionary<string, Delegate> eventDictionary = new Dictionary<string, Delegate>();

    /// <summary>
    /// 订阅事件
    /// </summary>
    public void Subscribe<T>(string eventName, Action<T> listener)
    {
        if (eventDictionary.ContainsKey(eventName))
        {
            eventDictionary[eventName] = Delegate.Combine(eventDictionary[eventName], listener);
        }
        else
        {
            eventDictionary[eventName] = listener;
        }
    }

    /// <summary>
    /// 取消订阅
    /// </summary>
    public void Unsubscribe<T>(string eventName, Action<T> listener)
    {
        if (eventDictionary.ContainsKey(eventName))
        {
            eventDictionary[eventName] = Delegate.Remove(eventDictionary[eventName], listener);
        }
    }

    /// <summary>
    /// 发布事件
    /// </summary>
    public void Publish<T>(string eventName, T data)
    {
        if (eventDictionary.ContainsKey(eventName))
        {
            (eventDictionary[eventName] as Action<T>)?.Invoke(data);
        }
    }
}
