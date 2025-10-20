using System.Collections.Generic;
using UnityEngine;

public abstract class RequestHandlerBase
{
    protected Queue<RequestBase> m_foreRequestsQueue;
    protected Queue<RequestBase> m_backRequestsQueue;
    public IBeat m_beat;

    public RequestHandlerBase(IBeat beat)
    {
        m_beat = beat;
        m_foreRequestsQueue = new Queue<RequestBase>();
        m_backRequestsQueue = new Queue<RequestBase>();
    }

    public abstract void ReceiveRequest(RequestBase request);
    protected virtual void OnUpdate() { }
    public void Update()
    {
        OnUpdate();
    }

    protected void EnqueueFore(RequestBase request)
    {
        m_foreRequestsQueue.Enqueue(request);
    }

    protected RequestBase DequeueFore()
    {
        if (m_foreRequestsQueue.Count == 0)
            return null;
        var req = m_foreRequestsQueue.Dequeue();
        return req;
    }

    protected void EnqueueBack(RequestBase request)
    {
        m_backRequestsQueue.Enqueue(request);
    }

    protected RequestBase DequeueBack()
    {
        if (m_backRequestsQueue.Count == 0)
            return null; // 或者抛出自定义异常，或者做其他处理
        return m_backRequestsQueue.Dequeue();
    }
}
