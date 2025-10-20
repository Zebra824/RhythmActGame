using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MyBehaviorTree
{
    public abstract class BehaviorTree
    {
        protected BehaviorNode root;
        protected Blackboard mBlackboard;
        protected GameObject mAgent;

        public BehaviorTree(Blackboard bb, GameObject agent)
        {
            mBlackboard = bb;
            mAgent = agent;
            Init(bb, agent);
        }

        public void Run()
        {
            root.EvaluateStatus(mAgent, mBlackboard);
        }

        protected abstract void Init(Blackboard bb, GameObject agent);
    }
}