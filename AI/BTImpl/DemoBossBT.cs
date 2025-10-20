using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MyBehaviorTree;
using System;

public class DemoBossBT : BehaviorTree
{
    public DemoBossBT(Blackboard bb, GameObject agent) : base(bb, agent)
    {
 
    }

    protected override void Init(Blackboard bb, GameObject agent)
    {
        AIController controller = agent.GetComponent<AIController>();
        Selector rootSelector = new Selector("RootSelector");

        #region 韧性倒地转阶段
        TaskNode zeroPoise = new ZeroPoiseTask("ZeroPoise");
        zeroPoise.AddDecorator(new PoiseDeco("PoiseDeco", 0, (targetPoise, agentPoise) => { return targetPoise == agentPoise; }));
        rootSelector.AddChild(zeroPoise);
        #endregion

        #region 音乐转阶段
        TaskNode phase1To2 = new Phase1To2("phase1To2");
        phase1To2.AddDecorator(new CheckBossPhase("phaseChecker", BossBTPhase.Phase1To2, (targetPhase, agentPhase) => { return targetPhase == agentPhase; }));
        rootSelector.AddChild(phase1To2);

        #endregion

        Selector phaseSelector = new Selector("PhaseSelector");
        rootSelector.AddChild(phaseSelector);

        #region 第二阶段行为树
        Selector phase2 = new Selector("phase2");
        phaseSelector.AddChild(phase2);
        phase2.AddDecorator(new CheckBossPhase("phaseChecker",
                                                BossBTPhase.Phase2,
                                                (targetPhase, agentPhase) => { return targetPhase == agentPhase; }));

        // TP平A四连击
        Sequence TP1and4 = new Sequence("TPAttack1and4");
        TP1and4.AddDecorator(new CheckAttackType("AttackTypeChecker",
                                                AttackType.TPAttack,
                                                (targetType, agentType) => { return (targetType & agentType) != 0; }));
        phase2.AddChild(TP1and4);
        TaskNode TPattack = new TPAttack("tpattack");
        TaskNode quadraAttack2 = new QuadraAttack("quadraAttack");
        TP1and4.AddChild(TPattack);
        TP1and4.AddChild(quadraAttack2);

        Selector phase2Attack = new Selector("phase2attack");
        phase2.AddChild(phase2Attack);
        phase2Attack.AddDecorator(new PlayerDistanceDeco("playerDistance",
                                                        controller.GetAttackRange(),
                                                        (threshold, distance) => { return distance <= threshold; }));
        TaskNode normalAttack2 = new NormalAttackTask("Attack1");
        TaskNode tripleAttack2 = new TripleAttack("Attack3");
        TaskNode quadraAttack = new QuadraAttack("Attack4");
        phase2Attack.AddChild(normalAttack2);
        phase2Attack.AddChild(tripleAttack2);
        phase2Attack.AddChild(quadraAttack);

        Selector phase2Move = new Selector("phase2Move");
        phase2.AddChild(phase2Move);
        phase2Move.AddDecorator(new PlayerDistanceDeco("playerDistance",
                                                        2 * controller.GetAttackRange(),
                                                        (threshold, distance) => { return distance >= threshold; }));
        TaskNode teleportation = new Teleportation("teleportation", 16);
        TaskNode longDash2 = new Dash("longDash", 10f, 5f, 8);
        TaskNode shortDash2 = new Dash("shortDash", 5f, 2f, 4);
        phase2Move.AddChild(teleportation);
        phase2Move.AddChild(longDash2);
        phase2Move.AddChild(shortDash2);

        TaskNode move2 = new MoveToPlayer("move");
        phase2.AddChild(move2);
        #endregion

        #region 第一阶段行为树
        Selector phase1 = new Selector("Phase1");
        phaseSelector.AddChild(phase1);
        phase1.AddDecorator(new CheckBossPhase("phaseChecker", BossBTPhase.Phase1, (targetPhase, agentPhase) => { return targetPhase == agentPhase; }));
    
        Selector phase1Attack = new Selector("Phase1Attack");
        phase1.AddChild(phase1Attack);
        phase1Attack.AddDecorator(new PlayerDistanceDeco("playerDistance",
                                                        controller.GetAttackRange(),
                                                        (threshold, distance) => { return distance <= threshold; }));

        TaskNode normalAttack = new NormalAttackTask("Phase1Attack1");
        TaskNode fastAttack = new FastAttack("phase1FastAttack");
        TaskNode tripleAttack = new TripleAttack("Attack3");
        phase1Attack.AddChild(tripleAttack);
        phase1Attack.AddChild(normalAttack);
        phase1Attack.AddChild(fastAttack);
        
        Selector phase1Move = new Selector("Phase1Move");
        phase1.AddChild(phase1Move);
        TaskNode longDash = new Dash("longDash", 10f, 5f, 8);
        TaskNode shortDash = new Dash("shortDash", 5f, 2f, 4);
        phase1Move.AddChild(longDash);
        phase1Move.AddChild(shortDash);
        phase1Move.AddDecorator(new PlayerDistanceDeco("playerDistance",
                                                        2 * controller.GetAttackRange(),
                                                        (threshold, distance) => { return distance >= threshold; }));
        TaskNode move1 = new MoveToPlayer("move");
        phase1.AddChild(move1);
        #endregion

        root = rootSelector;
    }
}
