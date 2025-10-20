using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MyBehaviorTree
{
    public abstract class BehaviorNode : Node
    {
        protected List<ServiceNode> services;
        protected List<DecoratorNode> decorators;
        
        public BehaviorNode(string name) : base(name)
        {
            services = new List<ServiceNode>();
            decorators = new List<DecoratorNode>();
        }

        public NodeStatus EvaluateStatus(GameObject agent, Blackboard bb)
        {
            if (decorators.Count > 0)
            {
                foreach (DecoratorNode node in decorators)
                {
                    if (!node.CheckCondition(agent, bb))
                    {
                        return NodeStatus.Failure;
                    }
                }
            }

            if (services.Count > 0)
            {
                foreach (ServiceNode node in services)
                {
                    node.TickService(agent, bb);
                }
            }

            return OnEvaluateStatus(agent, bb);
        }

        public void AddService(ServiceNode node)
        {
            node.Parent = this;
            services.Add(node);
        }

        public void AddDecorator(DecoratorNode node)
        {
            node.Parent = this;
            decorators.Add(node);
        }

        protected abstract NodeStatus OnEvaluateStatus(GameObject agent, Blackboard bb);
    }
}