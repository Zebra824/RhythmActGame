using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public interface IPlayerState
{
    bool onGround {  get; set; }
    bool isDead { get; set; }
    int state { get; set; }
}

public class StateHanderTest : StateHanderBase, IPlayerState
{
    public PlayerState m_state;

    public bool onGround { get; set; }
    public bool isDead { get; set; }
    public int state { get; set; }

    public StateHanderTest() : base()
    {
        m_stateConditions.Add(RequestID.Idle, () =>
        {
            if ((state & PlayerState.PlayerStateID.hurted) != 0)
            {
                return false;
            }
            return true;
        });
        m_stateConditions.Add(RequestID.Move, () =>
        {
            if ((state & PlayerState.PlayerStateID.hurted) != 0)
            {
                return false;
            }
            return true;
        });
        m_stateConditions.Add(RequestID.Attack, () =>
        {
            if ((state & PlayerState.PlayerStateID.hurted) != 0)
            {
                return false;
            }
            return true;
        });
        m_stateConditions.Add(RequestID.Jump, () =>
        {
            if ((state & PlayerState.PlayerStateID.hurted) != 0)
            {
                return false;
            }
            if (onGround)
                return true;
            return false;
        });
        m_stateConditions.Add(RequestID.CancelJump, () =>
        {
            if ((state & PlayerState.PlayerStateID.hurted) != 0)
            {
                return false;
            }
            
            return true;
        });
        m_stateConditions.Add(RequestID.Dash, () =>
        {
            if ((state & PlayerState.PlayerStateID.hurted) != 0)
            {
                return false;
            }
            return true;
        });
        m_stateConditions.Add(RequestID.Hurt, () =>
        {
            return true;
        });
        m_stateConditions.Add(RequestID.specialAttack, () =>
        {
            if ((state & (PlayerState.PlayerStateID.idle | PlayerState.PlayerStateID.move)) != 0 && onGround)
                return true;
            return false;
        });
        m_stateConditions.Add(RequestID.specialDash, () =>
        {
            if ((state & (PlayerState.PlayerStateID.idle | PlayerState.PlayerStateID.move)) != 0 && onGround)
                return true;
            return false;
        });
    }

    protected override void OnInit()
    {
        state = PlayerState.PlayerStateID.idle;
        isDead = false;
        onGround = true;
    }
}
