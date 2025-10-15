using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseManager<T> where T : new()
{
    private static T instanse;

    public static T Instanse
    {
        get
        {
            if (instanse == null)
                instanse = new T();
            return instanse;
        }
    }
}
