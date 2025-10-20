using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputBase
{
    protected InvokerBase m_invoker;        
    protected InputData m_inputData;
    protected InputActionAsset m_actionAsset;

    public InputBase(InvokerBase invoker, InputActionAsset actionAsset)
    {
        m_invoker = invoker;
        m_actionAsset = actionAsset;
        m_actionAsset.Enable();
    }

    public void Enable() 
    {
        OnEnable();
    }
    public void Disable() 
    {
        OnDisable();
    }
    public void Update()
    {
        OnUpdate();
        SendCommand();
    }

    public T GetInputData<T>() where T : InputData, new()
    {
        if (m_inputData == null)
            m_inputData = new T();
        return (T)m_inputData;
    }

    protected virtual void OnEnable() { }
    protected virtual void OnDisable() { }
    protected virtual void GetInput() { }
    protected virtual void OnUpdate() { }
    protected virtual void SendCommand() { }
}
