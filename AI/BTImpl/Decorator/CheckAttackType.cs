using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MyBehaviorTree;
using System;

public class CheckAttackType : DecoratorNode
{
    private AttackType _targetType;
    private Func<AttackType, AttackType, bool> _comparison;
    public CheckAttackType(string name, AttackType type, Func<AttackType, AttackType, bool> comparison) : base(name)
    {
        _targetType = type;
        _comparison = comparison;
    }

    protected override bool OnCheckCondition(GameObject agent, Blackboard bb)
    {
        AttackType agentType = agent.GetComponent<DemoBossController>().AttackType;
        return _comparison(_targetType, agentType);
    }
}
