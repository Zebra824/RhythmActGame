using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public enum TargetState
{
    Unknown,
    Found,
    Hidden
}

public struct TargetInfo
{
    public TargetState state;
    public Vector3 lastPosition;
    public Vector3 lastVelocity;

    public TargetInfo(Vector3 Position)
    {
        state = TargetState.Unknown;
        lastPosition = Position;
        lastVelocity = Vector3.zero;
    }
}

public class TargetComponent
{
    private int ID;
    private GameObject mAgent;
    private TargetInfo mLastKnownInfo;

    public TargetComponent(GameObject agent)
    {
        mAgent = agent;
        ID = mAgent.GetInstanceID();
        mLastKnownInfo = new TargetInfo(agent.transform.position);
        var system = PerceptionSystem.GetPerceptionSystem();
        system.RegisterTargetComponent(this);
    }

    public void OnUpdate()
    {

    }

    public bool IsKnown()
    {
        return mLastKnownInfo.state != TargetState.Unknown;
    }

    public int GetID()
    {
        return ID;
    }

    public GameObject GetAgent()
    {
        return mAgent;
    }

    public TargetInfo GetTargetInfo()
    {
        return mLastKnownInfo;
    }

    public void SetTargetState(TargetState newState)
    {
        mLastKnownInfo.state = newState;
    }
}
