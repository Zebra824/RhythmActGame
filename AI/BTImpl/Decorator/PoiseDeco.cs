using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MyBehaviorTree;
using System;

public class PoiseDeco : DecoratorNode
{
    private float _targetPoise;
    private Func<float, float, bool> _comparison;
    public PoiseDeco(string name, float poise, Func<float, float, bool> comparison) : base(name)
    {
        _targetPoise = poise;
        _comparison = comparison;
    }

    protected override bool OnCheckCondition(GameObject agent, Blackboard bb)
    {
        float agentPoise = agent.GetComponent<AIController>().GetPoise();
        return _comparison(_targetPoise, agentPoise);
    }
}
