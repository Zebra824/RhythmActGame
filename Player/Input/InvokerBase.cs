using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public abstract class InvokerBase
{
    protected RequestReceiverBase m_requestreceiver;
    public IBeat m_beat;

    public InvokerBase(RequestReceiverBase requestreceiver, IBeat beat)
    {
        m_requestreceiver = requestreceiver;
        m_beat = beat;
    }

    public void Update()
    {
        OnUpdate();
    }

    public abstract void InputCommand(string commandID);

    protected virtual void OnUpdate() {}

}
