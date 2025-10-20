using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MyBehaviorTree;

public class BossBT2 : BehaviorTree
{
    public BossBT2(Blackboard bb, GameObject agent) : base(bb, agent)
    {
        
    }

    protected override void Init(Blackboard bb, GameObject agent)
    {
        Selector rootSelector = new Selector("rootSelector");
        TaskNode attack1 = new NormalAttackTask("attack");
        TaskNode attack3 = new TripleAttack("attack3");
        rootSelector.AddChild(attack1);
        rootSelector.AddChild(attack3);
        
        root = rootSelector;

    }
}
