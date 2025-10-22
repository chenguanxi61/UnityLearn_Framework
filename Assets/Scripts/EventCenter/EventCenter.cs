using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 用于存储事件信息的基类
/// </summary>
public abstract class EventInfoBase {}
/// <summary>
/// 用于存储事件信息的类
/// </summary>
/// <typeparam name="T">事件参数类型</typeparam>
public class EventInfo<T> : EventInfoBase
{
    public UnityAction<T> actions;

    public EventInfo(UnityAction<T> action)
    {
        actions += action;
    }
}
/// <summary>
/// 用于存储无参数事件信息的类
/// </summary>
public class EventInfo : EventInfoBase
{
    public UnityAction actions;

    public EventInfo(UnityAction action)
    {
        actions += action;
    }
}

public class EventCenter : BaseManager<EventCenter>
{
    private Dictionary<E_EventType,EventInfoBase> eventDic = new Dictionary<E_EventType, EventInfoBase>();
    
    
    /// <summary>
    /// 触发事件
    /// </summary>
    /// <param name="eventName">事件名</param>
    public void EventTrigger<T>(E_EventType eventName, T info)
    {
        if (!eventDic.ContainsKey(eventName)) return;
        (eventDic[eventName] as EventInfo<T>)?.actions?.Invoke(info);
    }
    /// <summary>
    /// 触发无参数事件
    /// </summary>
    /// <param name="eventName">事件名</param>
    public void EventTrigger(E_EventType eventName)
    {
        if (!eventDic.ContainsKey(eventName)) return;
        (eventDic[eventName] as EventInfo)?.actions?.Invoke();
    }



    /// <summary>
    /// 添加事件监听
    /// </summary>
    /// <param name="eventName">事件名</param>
    /// <param name="action">响应事件</param>
    public void AddEventListener<T>(E_EventType eventName, UnityAction<T> action)
    {
        if (!eventDic.ContainsKey(eventName))
        {
            eventDic.Add(eventName, new EventInfo<T>(action));
        }
        else
        {
            (eventDic[eventName] as EventInfo<T>).actions += action;
        }
    }
    /// <summary>
    /// 添加无参数事件监听
    /// </summary>
    /// <param name="eventName">事件名</param>
    /// <param name="action">响应事件</param>
    public void AddEventListener(E_EventType eventName, UnityAction action)
    {
        if (!eventDic.ContainsKey(eventName))
        {
            eventDic.Add(eventName, new EventInfo(action));
        }
        else
        {
            (eventDic[eventName] as EventInfo).actions += action;
        }
    }
    /// <summary>
    /// 移除事件监听
    /// </summary>
    /// <param name="eventName">事件名</param>
    /// <param name="action">响应事件</param>
    public void RemoveEventListener<T>(E_EventType eventName, UnityAction<T> action)
    {
        if (!eventDic.ContainsKey(eventName)) return;
        
        (eventDic[eventName] as EventInfo<T>).actions -= action;
    }
    /// <summary>
    /// 移除无参数事件监听
    /// </summary>
    /// <param name="eventName">事件名</param>
    public void RemoveEventListener(E_EventType eventName, UnityAction action)
    {
        if (!eventDic.ContainsKey(eventName)) return;
        
        (eventDic[eventName] as EventInfo).actions -= action;
    }
    /// <summary>
    /// 移除指定事件监听
    /// </summary>
    /// <param name="eventName">事件名</param>
    public void RemoveAllEventListener<T>(E_EventType eventName)
    {
        if (eventDic.ContainsKey(eventName))
            eventDic.Remove(eventName);
    }
    /// <summary>
    /// 移除所有无参数事件监听
    /// </summary>
    public void RemoveAllEventListener(E_EventType eventName)
    {
        if (eventDic.ContainsKey(eventName))
            eventDic.Remove(eventName);
    }
    /// <summary>
    /// 移除所有事件监听
    /// </summary>
    public void RemoveAllEventListener()
    {
        eventDic.Clear();
    }
    
}
