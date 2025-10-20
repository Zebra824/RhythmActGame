using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RequestReceiverBase
{
    private BehaviourBase m_behaviour;
    public RequestHandlerBase m_requestHandler;
    public Dictionary<int, RequestNode> m_requestDic;
    public RequestReceiverBase(BehaviourBase behaviour, RequestHandlerBase requestHandler)
    {
        m_behaviour = behaviour;
        m_requestHandler = requestHandler;
        m_requestDic = new Dictionary<int, RequestNode>();
    }
    public virtual void RequestReceive(int requestID) { }
}
