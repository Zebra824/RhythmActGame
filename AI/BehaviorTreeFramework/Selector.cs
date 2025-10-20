using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// selector will evaluate child from left to right one by one
// return success immediately if selected child return success
// return fail if all children failed
namespace MyBehaviorTree
{
    public class Selector : CompositeNode
    {
        public Selector(string name) : base(name)
        {
        }

        protected override NodeStatus OnEvaluateStatus(GameObject agent, Blackboard blackboard)
        {
            for (int i = currentChild; i < children.Count; i++)
            {
                NodeStatus status = children[currentChild].EvaluateStatus(agent, blackboard);
                switch (status)
                {
                    case NodeStatus.Running:
                        return NodeStatus.Running;
                    case NodeStatus.Success:
                        currentChild = 0;
                        return NodeStatus.Success;
                    default:
                        currentChild++;
                        if (currentChild == children.Count)
                        {
                            currentChild = 0;
                            return NodeStatus.Failure;
                        }
                        continue;
                }
            }

            return NodeStatus.Failure;
        }
    }
}

