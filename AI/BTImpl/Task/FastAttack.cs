using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MyBehaviorTree;
using System;

public class FastAttack : TaskNode, IDisposable
{
    private bool _isRunning = false;
    private bool _isBeat = false;
    public FastAttack(string name) : base(name)
    {
        EventManager.Instance.AddListener(EventType.BeatStart, OnBeatStart);
    }

    protected override NodeStatus Action(GameObject agent, Blackboard bb)
    {
        Animator animator = agent.GetComponent<Animator>();
        if (!_isRunning)
        {
            AttackType attackType = agent.GetComponent<DemoBossController>().AttackType;
            if ((attackType & AttackType.Attack1Fast) == 0 || !_isBeat)
            {
                return NodeStatus.Failure;
            }

            animator.SetTrigger("Attack");
            animator.SetTrigger("Attack1Fast");
            _isRunning = true;
            agent.GetComponent<DemoBossController>().CanMove = false;
            return NodeStatus.Running;
        }
        else
        {
            var stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            if (stateInfo.IsName("Attack1Fast"))
            {
                if (stateInfo.normalizedTime >= 1.0f)
                {
                    _isRunning = false;
                    _isBeat = false;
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

    public void Dispose()
    {
        EventManager.Instance.RemoveListener(EventType.BeatStart, OnBeatStart);
    }
}
