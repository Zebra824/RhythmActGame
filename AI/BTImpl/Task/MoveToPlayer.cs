using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MyBehaviorTree;

public class MoveToPlayer : TaskNode
{
    private float m_error = 4f;
    public MoveToPlayer(string name) : base(name)
    {

    }

    protected override NodeStatus Action(GameObject agent, Blackboard bb)
    {
        DemoBossController controller = agent.GetComponent<DemoBossController>();
        if (!controller.CanMove)
        {
            return NodeStatus.Failure;
        }

        Rigidbody2D rb = agent.GetComponent<Rigidbody2D>();
        Transform trans = agent.transform;
        Animator animator = agent.GetComponent<Animator>();
        Vector2 playerPos = bb.player.transform.position;

        if (Vector2.Distance(playerPos, trans.position) <= controller.GetAttackRange())
        {
            animator.SetBool("Move", false);
            return NodeStatus.Success;
        }
        else
        {
            rb.velocity = (playerPos - (Vector2)trans.position).normalized * controller.GetSpeed();
            animator.SetBool("Move", true);
            return NodeStatus.Running;
        }
    }
}
