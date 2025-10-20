using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RequestNode : RequestBase
{
    public RequestNode(BehaviourBase behaviour, int requestID, Func<bool> exeCondition, int requestLife, int priority) :base
        (behaviour, requestID, exeCondition, requestLife, priority)
    {
        
    }
    public override void OnRequestExecute()
    {
        m_behaviour.ExecuteRequest(m_requestID);
        //Debug.Log($"执行请求id：{m_requestID}");
    }

    public override RequestBase Clone()
    {
        return new RequestNode(m_behaviour, m_requestID, m_exeCondition, m_requestLife, m_priority);
    }
    
    public override bool Equals(object obj)
    {
        return obj is RequestNode p && p.m_requestID == m_requestID; // 只比较 Id
    }

    public override int GetHashCode()
    {
        return m_requestID.GetHashCode();
    }
}
