using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BehaviourTest : BehaviourBase
{
    public IPlayerController m_player;
    public BehaviourTest(IPlayerController player) : base() 
    {
        m_player = player;
    }
    public override void ExecuteRequest(int requestID)
    {
        switch (requestID)
        {
            case RequestID.Idle:
                m_player.movement.ExecuteRequest(RequestID.Idle); break;
            case RequestID.Move:
                m_player.movement.ExecuteRequest(RequestID.Move); break;
            case RequestID.Attack:
                m_player.movement.ExecuteRequest(RequestID.Attack); break;
            case RequestID.Jump:
                m_player.movement.ExecuteRequest(RequestID.Jump); break;
            case RequestID.Dash:
                m_player.movement.ExecuteRequest(RequestID.Dash); break;
            case RequestID.Hurt:
                m_player.movement.ExecuteRequest(RequestID.Hurt); break;
            case RequestID.CancelJump:
                m_player.movement.ExecuteRequest(RequestID.CancelJump); break;
        }
    }

}
