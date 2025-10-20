using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MyBehaviorTree;
using System;

public class TPAttack : TaskNode, IDisposable
{
    private bool _isBeat = false;
    private bool _isRunning = false;
    private bool _canTP = false;

    public TPAttack(string name) : base(name)
    {
        EventManager.Instance.AddListener(EventType.BeatStart, OnBeatStart);
        EventManager.Instance.AddListener(EventType.TP, OnTP);
    }

    public void Dispose()
    {
        EventManager.Instance.RemoveListener(EventType.BeatStart, OnBeatStart);
        EventManager.Instance.RemoveListener(EventType.TP, OnTP);
    }

    protected override NodeStatus Action(GameObject agent, Blackboard bb)
    {
        if (!_isRunning)
        {
            if (!_canTP)
            {
                return NodeStatus.Failure;
            }

            Animator animator = agent.GetComponent<Animator>();
            var movement = (MovementTest)bb.player.GetComponent<PlayerController>().movement;
            Vector2 dir = movement.FacingDir;
            var controller = agent.GetComponent<AIController>();

            Vector3 scale = agent.transform.localScale;
            scale.x = Mathf.Abs(scale.x) * -dir.x;
            agent.transform.localScale = scale;
            agent.transform.position = new Vector3(-dir.x * controller.GetAttackRange() + bb.player.transform.position.x,
                                                    agent.transform.position.y);

            agent.GetComponent<DemoBossController>().CanMove = false;
            _canTP = false;

            if (_isBeat)
            {
                animator.SetTrigger("Attack");
                animator.SetTrigger("Attack1");
            }

            _isRunning = true;
            return NodeStatus.Running;
        }
        else
        {
            Animator animator = agent.GetComponent<Animator>();
            var stateInfo = animator.GetCurrentAnimatorStateInfo(0);

            if (stateInfo.IsName("Attack1"))
            {
                if (stateInfo.normalizedTime >= 1.0f)
                {
                    _isBeat = false;
                    _isRunning = false;
                    agent.GetComponent<DemoBossController>().CanMove = true;
                    return NodeStatus.Success;
                }
                return NodeStatus.Running;
            }
            else
            {
                _isRunning = false;
                _isBeat = false;
                agent.GetComponent<DemoBossController>().CanMove = true;
                return NodeStatus.Failure;
            }
        }
    }

    private void OnBeatStart()
    {
        _isBeat = true;
    }

    private void OnTP()
    {
        _canTP = true;
    }
}
