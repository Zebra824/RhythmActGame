using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class SingletonBase<T> where T : SingletonBase<T>
{
    private static T instance;

    public static T Instance
    {
        get
        {
            if (instance == null)
            {
                instance = Activator.CreateInstance(typeof(T), true) as T;
            }
            return instance;
        }
    }
}
