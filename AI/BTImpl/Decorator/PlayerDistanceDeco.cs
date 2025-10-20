using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MyBehaviorTree;
using System;

public class PlayerDistanceDeco : DecoratorNode
{
    private float _distThreshold;
    private Func<float, float, bool> _condition;
    public PlayerDistanceDeco(string name, float distance, Func<float, float, bool> condition) : base(name)
    {
        _distThreshold = distance;
        _condition = condition;
    }

    protected override bool OnCheckCondition(GameObject agent, Blackboard bb)
    {
        float dist = Vector2.Distance(bb.player.transform.position, agent.transform.position);
        return _condition(_distThreshold, dist);
    }
}
