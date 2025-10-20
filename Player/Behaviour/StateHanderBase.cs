using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateHanderBase 
{
    public Dictionary<int, Func<bool>> m_stateConditions;

    public StateHanderBase()
    {
        m_stateConditions = new Dictionary<int, Func<bool>>();
    }

    public Func<bool> GetStateCondition(int requestID)
    {
        return m_stateConditions[requestID];
    }

    public void Init()
    {
        OnInit();
    }

    protected virtual void OnInit() { }
}
