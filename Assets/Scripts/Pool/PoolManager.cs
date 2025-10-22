using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 单类型对象池（管理同一种Prefab）
/// </summary>
public class PoolData
{
    public Transform parent; // 抽屉父节点
    private Stack<GameObject> poolStack = new Stack<GameObject>(); // 未使用对象
    private List<GameObject> usingList = new List<GameObject>();   // 使用中对象
    
    private int maxNum;

    public int Count => poolStack.Count;
    public int UsingCount => usingList.Count;

    public PoolData(string name, Transform poolRoot)
    {
        parent = new GameObject(name + "_Pool").transform;
        parent.SetParent(poolRoot);
        
    }

    /// <summary>
    /// 将对象加入使用中列表
    /// </summary>
    public void PushUsing(GameObject obj)
    {
        if (!usingList.Contains(obj))
            usingList.Add(obj);
    }

    /// <summary>
    /// 回收对象到池
    /// </summary>
    public void PushObj(GameObject obj)
    {
        if (obj == null) return;
        if (poolStack.Contains(obj)) return; // 防止重复回收

        obj.SetActive(false);
        obj.transform.SetParent(parent);
        usingList.Remove(obj);
        poolStack.Push(obj);
    }

    /// <summary>
    /// 从池中取出对象（若空则复用最旧的使用中对象）
    /// </summary>
    public GameObject PopObj()
    {
        GameObject obj;

        if (Count > 0)
        {
            obj = poolStack.Pop();
        }
        else
        {
            // 没有空闲对象，复用最早的
            obj = usingList[0];
            usingList.RemoveAt(0);
        }

        usingList.Add(obj);
        obj.transform.SetParent(null);
        obj.SetActive(true);
        return obj;
    }

    /// <summary>
    /// 清理池中未使用的对象
    /// </summary>
    public void Clear()
    {
        while (poolStack.Count > 0)
        {
            GameObject.Destroy(poolStack.Pop());
        }
        usingList.Clear();
    }
}


/// <summary>
/// 对象池总管理器（单例）
/// </summary>
public class PoolManager : BaseManager<PoolManager>
{
    private Dictionary<string, PoolData> poolDic = new Dictionary<string, PoolData>();
    private Transform poolRoot;

    /// <summary>
    /// 获取或创建对象
    /// </summary>
    /// <param name="key">资源路径（Resources下）</param>
    /// <param name="maxNum">该类型最大实例数</param>
    public GameObject GetObj(string key, int maxNum = 50)
    {
        EnsureRootExists();

        if (!poolDic.TryGetValue(key, out var pool))
        {
            pool = new PoolData(key, poolRoot);
            poolDic.Add(key, pool);
        }

        GameObject go = null;

        // 若池中有空闲对象
        if (pool.Count > 0)
        {
            go = pool.PopObj();
        }
        else
        {
            // 没空闲对象时判断上限
            if (pool.UsingCount < maxNum)
            {
                // 创建新对象
                go = GameObject.Instantiate(Resources.Load<GameObject>(key));
                go.name = key;
                pool.PushUsing(go);
            }
            else
            {
                // 超出上限则复用最旧对象
                go = pool.PopObj();
            }
        }

        return go;
    }

    /// <summary>
    /// 回收对象
    /// </summary>
    public void PushObj(string key, GameObject obj)
    {
        if (obj == null) return;
        if (!poolDic.ContainsKey(key))
        {
            // 如果该类型池不存在，直接销毁对象以防内存泄漏
            GameObject.Destroy(obj);
            return;
        }

        poolDic[key].PushObj(obj);
    }

    /// <summary>
    /// 清空所有对象池
    /// </summary>
    public void Clear()
    {
        foreach (var pool in poolDic.Values)
        {
            pool.Clear();
            if (pool.parent != null)
                GameObject.Destroy(pool.parent.gameObject);
        }
        poolDic.Clear();
    }

    /// <summary>
    /// 确保PoolRoot存在
    /// </summary>
    private void EnsureRootExists()
    {
        if (poolRoot == null)
        {
            GameObject root = new GameObject("PoolRoot");
            poolRoot = root.transform;
            Object.DontDestroyOnLoad(root);
        }
    }
}
