using System.Collections.Generic;
using UnityEngine;

public class RequestHandlerTest : RequestHandlerBase
{
    public RequestHandlerTest(IBeat beat) : base(beat)
    {
        
    }

    public override void ReceiveRequest(RequestBase request)
    {
        if (m_foreRequestsQueue.Contains(request))
        {
            return;
        }
        
        EnqueueFore(request);
    }
    protected override void OnUpdate()
    {
        int count = m_foreRequestsQueue.Count;

        if (m_backRequestsQueue.Count > 0)
        {
            for (int i = 0; i < m_backRequestsQueue.Count; i++)
            {
                var req = DequeueBack();
                if (req != null) EnqueueFore(req);
            }
        }

        int priority = int.MaxValue;
        RequestBase request = null;
        for (int i = 0; i < count; i++)
        {
            var curRequest = m_foreRequestsQueue.Peek();
            if (curRequest == null)
            {
                DequeueFore();
                continue;
            }
            bool exe = curRequest.m_exeCondition();
            bool over = curRequest.RequestUpdate();

            if (exe && curRequest.m_priority <= priority)
            {
                request = curRequest;
            }

            if (over)
            {
                curRequest.m_curRequestLife = 0;
                DequeueFore();
                continue;
            }

            EnqueueBack(DequeueFore());
        }

        if (request != null)
            request.RequestExecute();
    }
}
