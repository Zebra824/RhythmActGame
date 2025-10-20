using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RequestBase
{
    public int m_requestID;
    public int m_requestLife;
    public int m_curRequestLife;
    public int m_priority;
    public BehaviourBase m_behaviour;
    public Func<bool> m_exeCondition;
    public RequestBase(BehaviourBase behaviour, int requestID, Func<bool> exeCondition, int requestLife, int priority)
    {
        m_requestID = requestID;
        m_behaviour = behaviour;
        m_exeCondition = exeCondition;
        m_requestLife = requestLife;
        m_curRequestLife = requestLife;
        m_priority = priority;
    }

    public void RequestExecute()
    {
        OnRequestExecute();
    }
    public virtual bool RequestUpdate()
    {
        m_curRequestLife--;
        if (m_curRequestLife <= 0)
            return true;
        return false;
    }

    public virtual RequestBase Clone()
    {
        return new RequestBase(m_behaviour, m_requestID, m_exeCondition, m_requestLife, m_priority);
    }

    public virtual void OnRequestExecute() { }
}
