using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

public class CheckEventBD : Conditional
{
    public SharedBool Beat;
    public EventType type;

    public override void OnAwake()
    {
        EventManager.Instance.AddListener(type, OnBeat);
    }
	
    public override TaskStatus OnUpdate()
    {
        return Beat.Value ? TaskStatus.Success : TaskStatus.Failure;
    }

    private void OnBeat()
    {
        Beat.Value = true;
    }
}
