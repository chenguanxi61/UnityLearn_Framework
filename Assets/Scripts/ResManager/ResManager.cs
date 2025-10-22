using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Object = UnityEngine.Object;

/// <summary>
/// 资源加载管理器
/// </summary>
public class ResManager : BaseManager<ResManager>
{
    public ResManager(){}
    /// <summary>
    /// 异步加载资源
    /// </summary>
    /// <param name="path">资源路径</param>
    /// <param name="callback">加载完成回调</param>
    /// <typeparam name="T">资源类型</typeparam>
    public void LoadAsync<T> (string path,UnityAction<T> callback) where T : Object
    {
        MonoManager.Instance.StartCoroutine(RealLoadAsync<T>(path, callback));
    }
    
    private IEnumerator RealLoadAsync<T>(string path,UnityAction<T> callback) where T : Object
    {
        // 异步加载资源
        ResourceRequest request = Resources.LoadAsync<T>(path);
        yield return request;
        //将加载到的资源返回给调用者
        callback?.Invoke(request.asset as T);
    }
    
    /// <summary>
    /// 异步加载资源
    /// </summary>
    /// <param name="path">资源路径</param>
    /// <param name="type">资源类型</param>
    /// <param name="callback">加载完成回调</param>
    public void LoadAsync (string path,Type type, UnityAction<Object> callback) 
    {
        MonoManager.Instance.StartCoroutine(RealLoadAsync(path,type, callback));
    }
    private IEnumerator RealLoadAsync(string path,Type type,UnityAction<Object> callback) 
    {
        // 异步加载资源
        ResourceRequest request = Resources.LoadAsync(path,type);
        yield return request;
        //将加载到的资源返回给调用者
        callback?.Invoke(request.asset);
    }
}
