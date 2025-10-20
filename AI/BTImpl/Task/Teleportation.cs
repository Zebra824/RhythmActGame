using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MyBehaviorTree;
using System;

public class Teleportation : TaskNode, IDisposable
{
    private float _cd;
    private float _cdCounter;

    public Teleportation(string name, float cd) : base(name)
    {
        _cd = cd;
        EventManager.Instance.AddListener(EventType.BeatStart, OnBeatStart);
    }

    public void Dispose()
    {
        EventManager.Instance.RemoveListener(EventType.BeatStart, OnBeatStart);
    }

    protected override NodeStatus Action(GameObject agent, Blackboard bb)
    {
        MoveType moveType = agent.GetComponent<DemoBossController>().MoveType;
        if ((moveType & MoveType.Teleportation) == 0 || _cdCounter < _cd)
        {
            return NodeStatus.Failure;
        }

        var movement = (MovementTest)bb.player.GetComponent<PlayerController>().movement;
        Vector2 dir = movement.FacingDir;
        var controller = agent.GetComponent<AIController>();

        Vector3 scale = agent.transform.localScale;
        scale.x = Mathf.Abs(scale.x) * -dir.x;
        agent.transform.localScale = scale;

        agent.transform.position = new Vector3(-dir.x * controller.GetAttackRange() + bb.player.transform.position.x,
                                                agent.transform.position.y);
        _cdCounter = 0f;

        return NodeStatus.Success;
    }

    private void OnBeatStart()
    {
        _cd++;
    }
}
