using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MyBehaviorTree;

public class ZeroPoiseTask : TaskNode
{
    private bool _isRunning = false;
    public ZeroPoiseTask(string name) : base(name)
    {

    }

    protected override NodeStatus Action(GameObject agent, Blackboard bb)
    {
        Animator animator = agent.GetComponent<Animator>();

        if (!_isRunning)
        {
            agent.transform.position = bb.transform.position;
            animator.SetTrigger("ZeroPoise");
            _isRunning = true;
            agent.GetComponent<AIController>().IsInvincible = true;
            return NodeStatus.Running;
        }
        else
        {
            var stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            if (stateInfo.normalizedTime < 1.0f)
            {
                return NodeStatus.Running;
            }
            else
            {
                agent.GetComponent<DemoBossController>().SetPhase(BossBTPhase.Phase2);
                _isRunning = false;
                agent.GetComponent<DemoBossController>().SetPoise(84);
                agent.GetComponent<AIController>().IsInvincible = false;
                return NodeStatus.Success;
            }
        }
    }
}
