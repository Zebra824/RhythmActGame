using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MyBehaviorTree;
using AK.Wwise;
using RhythmActGame.Audio.Runtime;
using System;

public class NormalAttackTask : TaskNode, IDisposable
{
    private bool _isRunning = false;
    private string _animName;
    private bool _isBeat = false;
    public NormalAttackTask(string name) : base(name)
    {
        EventManager.Instance.AddListener(EventType.NormalAttack, OnBeatStart);
    }

    protected override NodeStatus Action(GameObject agent, Blackboard bb)
    {
        Animator animator = agent.GetComponent<Animator>();

        if (!_isRunning)
        {
            AttackType attackType = agent.GetComponent<DemoBossController>().AttackType;
            if (!_isBeat)
            {
                return NodeStatus.Failure;
            }
            
            animator.SetTrigger("Attack1");
            _isRunning = true;
            agent.GetComponent<DemoBossController>().CanMove = false;
            return NodeStatus.Running;
        }
        else
        {
            var stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            if (stateInfo.IsName("Attack1"))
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
        EventManager.Instance.RemoveListener(EventType.NormalAttack, OnBeatStart);
    }
    
}
