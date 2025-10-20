using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct TargetData
{
    public bool bClearLOS;
    public float awareness;

    public TargetData(bool bClearLOS = false, float awareness = 0f)
    {
        this.bClearLOS = bClearLOS;
        this.awareness = awareness;
    }
}

public struct VisionParameter
{
    public float VisionAngle;
    public float VisionDistance;

    public VisionParameter(float angle, float distance)
    {
        VisionAngle = angle;
        VisionDistance = distance;
    }
}


public class PerceptionComponent
{
    private VisionParameter mVision;
    private Dictionary<int, TargetData> mTargetData;
    private GameObject mAgent;
    private float timeToAcknowledge = 1f;
    private float timeToLose = 2f;

    public PerceptionComponent(float VisionAngle, float VistionDistance, GameObject agent)
    {
        mVision = new VisionParameter(VisionAngle, VistionDistance);
        mTargetData = new Dictionary<int, TargetData>();   
        mAgent = agent;
        var system = PerceptionSystem.GetPerceptionSystem();
        system.RegisterPerceptionComponent(this);
    }

    public void UpdateAllTargetData(float deltaTime)
    {
        PerceptionSystem system = PerceptionSystem.GetPerceptionSystem();
        if (system)
        {
            List<TargetComponent> targetComponents = system.GetAllTargetComponents();
            if (targetComponents.Count == 0)
            {
                return;
            }

            foreach (var component in targetComponents)
            {
                UpdateTargetData(component, deltaTime);
            }
        }
    }

    private void UpdateTargetData(TargetComponent targetComponent, float deltaTime)
    {
        if (mTargetData.TryGetValue(targetComponent.GetID(), out TargetData targetData))
        {
            GameObject targetAgent = targetComponent.GetAgent();
            targetData.bClearLOS = HasClearLOS(targetAgent);
            float changeValue = targetData.bClearLOS ? timeToAcknowledge : -timeToLose;
            if (targetComponent.GetTargetInfo().state == TargetState.Unknown)
            {
                targetComponent.SetTargetState(TargetState.Hidden);
            }
            float changeValuePerSecond = 1.0f / changeValue;
            targetData.awareness += changeValuePerSecond * deltaTime;
            targetData.awareness = Mathf.Clamp(targetData.awareness, 0f, 1.0f);
            if (targetData.awareness >= 1f)
            {
                targetComponent.SetTargetState(TargetState.Found);
            }
            else if (targetData.awareness <= 0f)
            {
                targetComponent.SetTargetState(TargetState.Hidden);
            }
            mTargetData[targetComponent.GetID()] = targetData;
        }
        else
        {
            targetData = new TargetData();
            mTargetData.Add(targetComponent.GetID(), targetData);
        }
    }

    public TargetComponent GetCurrentTarget()
    {
        var system = PerceptionSystem.GetPerceptionSystem();
        if (system && system.GetAllTargetComponents().Count > 0)
        {
            var target = system.GetAllTargetComponents()[0];
            if (target.IsKnown())
            {
                return target;
            }
        }
        
        return null;
    }

    public bool GetCurrentTargetState(out TargetState stateOut, out TargetData dataOut)
    {
        var target = GetCurrentTarget();
        if (target != null)
        {
            if (target.IsKnown())
            {
                stateOut = target.GetTargetInfo().state;
                dataOut = mTargetData[target.GetID()];
                return true;
            }
        }
        
        stateOut = new TargetState();
        dataOut = new TargetData();
        return false;
    }

    public TargetData GetTargetData(TargetComponent targetComponent)
    {
        return mTargetData[targetComponent.GetID()];
    }

    private bool HasClearLOS(GameObject target)
    {
        Vector3 agentPos = mAgent.transform.position;
        Vector3 targetPos = target.transform.position + new Vector3(0, 1f, 0);
        Vector3 directionToTarget = (targetPos - agentPos).normalized;
        float distance = Vector3.Distance(agentPos, targetPos);
        float angle = Vector3.Angle(directionToTarget, mAgent.transform.forward);

        if (distance > mVision.VisionDistance || angle > mVision.VisionAngle * 0.5f)
        {
            return false;
        }

        if (Physics.Raycast(agentPos, directionToTarget, out RaycastHit hitInfo, distance))
        {
            return true;
        }

        return false;
    }
}
