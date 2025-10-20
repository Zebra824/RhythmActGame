using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovementBase 
{
    public InputBase m_input;

    public Rigidbody2D m_rig;
    public Transform m_transform;
    public Animator m_anim;

    public MovementBase(Rigidbody2D rig, Transform transform, Animator anim)
    {
        m_rig = rig;
        m_transform = transform;
        m_anim = anim;
    }

    public void Update()
    {
        OnUpdate();
    }
    public void FixedUpdate()
    {
        OnFixedUpdate();
    }

    public virtual void ExecuteRequest(int requestID) { }

    public void SetInput(InputBase input)
    {
        m_input = input;
    }

    public virtual void OnUpdate() { }
    public virtual void OnFixedUpdate() { }
}
