using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MyBehaviorTree;
using System;
using System.Net.Http.Headers;

public class CheckBossPhase : DecoratorNode
{
    private BossBTPhase _targetPhase;
    private Func<BossBTPhase, BossBTPhase, bool> _comparison;
    public CheckBossPhase(string name, BossBTPhase phase, Func<BossBTPhase, BossBTPhase, bool> comparison) : base(name)
    {
        _targetPhase = phase;
        _comparison = comparison;
    }

    protected override bool OnCheckCondition(GameObject agent, Blackboard bb)
    {
        BossBTPhase agentPhase = agent.GetComponent<DemoBossController>().GetPhase();
        return _comparison(_targetPhase, agentPhase);
    }
}
