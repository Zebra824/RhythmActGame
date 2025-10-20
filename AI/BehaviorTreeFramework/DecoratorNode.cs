using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MyBehaviorTree
{
    public abstract class DecoratorNode : Node
    {
        public DecoratorNode(string name) : base(name)
        {
        }

        public bool CheckCondition(GameObject agent, Blackboard bb)
        {
            return OnCheckCondition(agent, bb);
        }

        protected abstract bool OnCheckCondition(GameObject agent, Blackboard bb);
    }
}
