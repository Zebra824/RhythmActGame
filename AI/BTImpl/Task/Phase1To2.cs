using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MyBehaviorTree;

public class Phase1To2 : TaskNode
{
    private bool _isRunning = false;
    public Phase1To2(string name) : base(name)
    {
    }

    protected override NodeStatus Action(GameObject agent, Blackboard bb)
    {
        Animator animator = agent.GetComponent<Animator>();
        var stateInfo = animator.GetCurrentAnimatorStateInfo(0);

        if (!_isRunning)
        {
            agent.transform.position = bb.transform.position;
            animator.SetTrigger("Phase1To2");
            _isRunning = true;
            agent.GetComponent<AIController>().IsInvincible = true;
            agent.GetComponent<DemoBossController>().CanMove = false;
            return NodeStatus.Running;
        }
        else
        {
            if (stateInfo.normalizedTime < 1.0f)
            {
                return NodeStatus.Running;
            }
            else
            {
                agent.GetComponent<DemoBossController>().SetPhase(BossBTPhase.Phase2);
                _isRunning = false;
                agent.GetComponent<AIController>().IsInvincible = false;
                agent.GetComponent<DemoBossController>().CanMove = true;
                return NodeStatus.Success;
            }
        }
    }
}
