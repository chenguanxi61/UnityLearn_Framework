using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class MonoManager : MonoBehaviour 
{
    private static MonoManager instance;

    public static MonoManager Instance
    {
        get
        {
            if (instance == null)
            {
                GameObject go = new GameObject("MonoManager");
                instance = go.AddComponent<MonoManager>();
                DontDestroyOnLoad(go);
            }
            return instance;
        }
    }
    
    private event UnityAction updateEvent;
    private event UnityAction fixedUpdateEvent;
    private event UnityAction lateUpdateEvent;
    
    public void AddUpdateListener(UnityAction action)
    {
        updateEvent += action;
    }
    public void AddFixedUpdateListener(UnityAction action)
    {
        fixedUpdateEvent += action;
    }
    public void AddLateUpdateListener(UnityAction action)
    {
        lateUpdateEvent += action;
    }
    
    public void RemoveUpdateListener(UnityAction action)
    {
        updateEvent -= action;
    }
    public void RemoveFixedUpdateListener(UnityAction action)
    {
        fixedUpdateEvent -= action;
    }
    public void RemoveLateUpdateListener(UnityAction action)
    {
        lateUpdateEvent -= action;
    }
    
    private void Update()
    {
        updateEvent?.Invoke();
    }
    private void FixedUpdate()
    {
        fixedUpdateEvent?.Invoke();
    }
    private void LateUpdate()
    {
        lateUpdateEvent?.Invoke();
    }
    
}
