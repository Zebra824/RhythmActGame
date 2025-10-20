using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MyBehaviorTree
{
    public abstract class ServiceNode : Node
    {
        protected float tickTime;
        protected float lastTickTime;
        public ServiceNode(string name, float tickTime = 0) : base(name)
        {
            this.tickTime = tickTime;
            lastTickTime = 0f;
        }

        public void TickService(GameObject agent, Blackboard bb)
        {
            if (Time.time - lastTickTime >= tickTime)
            {
                OnTickService(agent, bb);
                lastTickTime = Time.time;
            }
        }

        protected abstract void OnTickService(GameObject agent, Blackboard bb);
    }
}
