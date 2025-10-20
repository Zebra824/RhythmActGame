using UnityEngine;
using MyBehaviorTree;
using System;

public class QuadraAttack : TaskNode, IDisposable
{
    private bool _isRunning = false;
    private bool _isBeat = false;
    public QuadraAttack(string name) : base(name)
    {
        EventManager.Instance.AddListener(EventType.QuadraAttack, OnQuadraBeat);
    }

    public void Dispose()
    {
        EventManager.Instance.RemoveListener(EventType.QuadraAttack, OnQuadraBeat);
    }

    protected override NodeStatus Action(GameObject agent, Blackboard bb)
    {
        Animator animator = agent.GetComponent<Animator>();

        if (!_isRunning)
        {
            AttackType attackType = agent.GetComponent<DemoBossController>().AttackType;
            if ((attackType & AttackType.Attack4) == 0 || !_isBeat)
            {
                return NodeStatus.Failure;
            }

            animator.SetTrigger("Attack");
            animator.SetTrigger("Attack4");
            _isRunning = true;
            agent.GetComponent<DemoBossController>().CanMove = false;
            return NodeStatus.Running;
        }
        else
        {
            var stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            if (stateInfo.IsName("Attack4"))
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

    private void OnQuadraBeat()
    {
        _isBeat = true;
    }
}
