using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// sequence will try to execute all children from left to right
// return success if all children success
// return fail immediately if one child fail
namespace MyBehaviorTree
{
    public class Sequence : CompositeNode
    {
        public Sequence(string name) : base(name)
        {
        }

        protected override NodeStatus OnEvaluateStatus(GameObject agent, Blackboard blackboard)
        {
            for (int i = currentChild; i < children.Count; i++)
            {
                NodeStatus status = children[i].EvaluateStatus(agent, blackboard);
                switch (status)
                {
                    case NodeStatus.Running:
                        return NodeStatus.Running;
                    case NodeStatus.Failure:
                        currentChild = 0;
                        return NodeStatus.Failure;
                    default:
                        currentChild++;
                        if (currentChild == children.Count)
                        {
                            currentChild = 0;
                            return NodeStatus.Success;
                        }
                        continue;
                }
            }

            return NodeStatus.Success;
        }
    }
}
