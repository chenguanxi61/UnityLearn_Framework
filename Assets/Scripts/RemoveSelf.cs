using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RemoveSelf : MonoBehaviour
{
    public string name;
    void OnEnable()
    {
        Invoke("Remove",2f);
    }
    void Remove()
    {
        PoolManager.Instanse.PushObj(name, gameObject);
    }

    void Update()
    {
        
    }
   
}
