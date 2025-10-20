using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RequestReceiverTest : RequestReceiverBase
{
    IPlayerController m_player;
    public RequestReceiverTest(BehaviourBase behaviour, RequestHandlerBase requestHandler, IPlayerController player) : base(behaviour, requestHandler)
    {
        m_player = player;
        StateHanderBase stateHander = m_player.stateHander;
        Init(behaviour, stateHander);
    }

    public override void RequestReceive(int requestID)
    {
        if (m_requestDic.TryGetValue(requestID, out RequestNode request))
        {
            m_requestHandler.ReceiveRequest(request.Clone());
        }
    }

    private void Init(BehaviourBase behaviour, StateHanderBase stateHander)
    {
        m_requestDic.Add(RequestID.Idle, new RequestNode(behaviour, RequestID.Idle, stateHander.GetStateCondition(RequestID.Idle), 1, Priority.ten));
        m_requestDic.Add(RequestID.Move, new RequestNode(behaviour, RequestID.Move, stateHander.GetStateCondition(RequestID.Move), 1, Priority.nine));
        m_requestDic.Add(RequestID.Attack, new RequestNode(behaviour, RequestID.Attack, stateHander.GetStateCondition(RequestID.Attack), 1, Priority.three));
        m_requestDic.Add(RequestID.Jump, new RequestNode(behaviour, RequestID.Jump, stateHander.GetStateCondition(RequestID.Jump), 15, Priority.three));
        m_requestDic.Add(RequestID.CancelJump, new RequestNode(behaviour, RequestID.CancelJump, stateHander.GetStateCondition(RequestID.CancelJump), 1, Priority.one));
        m_requestDic.Add(RequestID.Dash, new RequestNode(behaviour, RequestID.Dash, stateHander.GetStateCondition(RequestID.Dash), 1, Priority.one));
        m_requestDic.Add(RequestID.Hurt, new RequestNode(behaviour, RequestID.Hurt, stateHander.GetStateCondition(RequestID.Hurt), 1, Priority.zero));
    }
}

public class RequestID
{
    public const int Idle = 0;
    public const int Move = 1;
    public const int Attack = 2;
    public const int Jump = 3;
    public const int Dash = 4;
    public const int specialAttack = 6;
    public const int specialDash = 8;
    public const int Hurt = 7;
    public const int CancelJump = 5;
}
public class Priority
{
    public const int zero = 0;
    public const int one = 1;
    public const int two = 2;
    public const int three = 3;
    public const int four = 4;
    public const int five = 5;
    public const int six = 6;
    public const int seven = 7;
    public const int eight = 8;
    public const int nine = 9;
    public const int ten = 10;
}

