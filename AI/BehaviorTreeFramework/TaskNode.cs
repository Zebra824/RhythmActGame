using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MyBehaviorTree
{
    public abstract class TaskNode : BehaviorNode
    {
        public TaskNode(string name) : base(name)
        {
        }

        protected override NodeStatus OnEvaluateStatus(GameObject agent, Blackboard blackboard)
        {
            return Action(agent, blackboard);
        }

        protected abstract NodeStatus Action(GameObject agent, Blackboard bb);
    }
}
