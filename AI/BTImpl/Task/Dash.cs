using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MyBehaviorTree;
using System;

public class Dash : TaskNode, IDisposable
{
    private float dashRange;
    private float dashSpeed;
    private Vector2 dashStartPos;
    private bool isDash = false;
    private float _cd;
    private float _cdCount = 0;
    public Dash(string name, float dashRange, float dashSpeed, float cd) : base(name)
    {
        this.dashRange = dashRange;
        this.dashSpeed = dashSpeed;
        _cd = cd;
        EventManager.Instance.AddListener(EventType.BeatStart, OnBeatStart);
    }

    public void Dispose()
    {
        EventManager.Instance.RemoveListener(EventType.BeatStart, OnBeatStart);
    }

    protected override NodeStatus Action(GameObject agent, Blackboard bb)
    {
        MoveType moveType = agent.GetComponent<DemoBossController>().MoveType;
        if ((moveType & MoveType.Dash) == 0 ||_cdCount < _cd)
        {
            return NodeStatus.Failure;
        }

        Transform playerTrans = bb.player.transform;
        Transform mTrans = agent.transform;
        Rigidbody2D rb = agent.GetComponent<Rigidbody2D>();
        Animator animator= rb.GetComponent<Animator>();

        if (!isDash)
        {
            dashStartPos = mTrans.position;
            rb.velocity = (playerTrans.position - mTrans.position).normalized * dashSpeed;//可能出现物理与动画不匹配问题
            isDash = true;
            _cdCount = 0;
            animator.SetTrigger("Dash");
            return NodeStatus.Running;
        }
        else
        {
            float movedDistance = Vector2.Distance(mTrans.position, dashStartPos);
            if (movedDistance >= dashRange)
            {
                rb.velocity = Vector2.zero;
                isDash = false;
                return NodeStatus.Success;
            }

            return NodeStatus.Running;
        }
    }

    private void OnBeatStart()
    {
        _cd++;
    }
}
