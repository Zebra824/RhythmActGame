using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MyBehaviorTree
{
    public abstract class CompositeNode : BehaviorNode
    {
        protected List<BehaviorNode> children;
        protected int currentChild;

        public CompositeNode(string name) : base(name)
        {
            currentChild = 0;
            children = new List<BehaviorNode>();
        }

        public void AddChild(BehaviorNode node)
        {
            node.Parent = this;
            children.Add(node);
        }
    }
}
