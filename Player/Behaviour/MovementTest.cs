using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovementTest : MovementBase
{
    public MovementTest(Rigidbody2D rig, Transform transform, Animator anim, StateHanderBase stateHandler, PlayerControllerData data) : base(rig, transform, anim)
    {
        m_stateHandler = (StateHanderTest)stateHandler;
        _data = data;
        _controller = transform.GetComponent<PlayerController>();
    }

    public Vector2 moveDir = Vector2.zero;
    private float _jumpSpeed = 20f;
    private float m_dashSpeed = 10f;
    private Vector2 m_facingDir = Vector2.right;
    private StateHanderTest m_stateHandler;
    private PlayerControllerData _data;
    public bool isStopHorizontalInput = false;
    public bool canDash = true;

    private float _accelerationTimer = 0f;
    private float _decelerationTimer = 0f;
    private float _longJumpTimer;
    private bool _isJump;
    private bool _isDash;
    private bool _isHurt;
    private float _dashTimer;
    private PlayerController _controller;

    public override void OnUpdate()
    {
        if ((m_stateHandler.state & PlayerState.PlayerStateID.idle) != 0)
        {
            m_anim.SetBool("Move", false);
        }
        if ((m_stateHandler.state & PlayerState.PlayerStateID.hurted) != 0)
        {
            OnHurt();
        }

        UpdateMoveTimer();
    }

    public override void OnFixedUpdate()
    {
        if ((m_stateHandler.state & PlayerState.PlayerStateID.attack) != 0)
        {
            // NormalAttack();
            // EndAttack();
        }
        if ((m_stateHandler.state & PlayerState.PlayerStateID.jump) != 0)
        {
            Jump();
        }
        if ((m_stateHandler.state & PlayerState.PlayerStateID.move) != 0)
        {
            Move();
        }
        if (!isStopHorizontalInput)
        {
            UpdateFacingDirection();
            UpdateHorizontalInput();
        }
        else
        {
            //m_rig.velocity = new Vector2(0f, m_rig.velocity.y);
        }
        if ((m_stateHandler.state & PlayerState.PlayerStateID.dash) != 0)
        {
            Dash();
        }
    }

    public override void ExecuteRequest(int requestID)
    {
        switch (requestID)
        {
            case RequestID.Idle:
                m_stateHandler.state = PlayerState.PlayerStateID.idle;
                break;
            case RequestID.Move:
                m_stateHandler.state = PlayerState.PlayerStateID.move;
                break;
            case RequestID.Jump:
                m_stateHandler.state = PlayerState.PlayerStateID.jump;
                break;
            case RequestID.Attack:
                NormalAttack();
                EndAttack();
                break;
            case RequestID.Dash:
                m_stateHandler.state = PlayerState.PlayerStateID.dash;
                break;
            case RequestID.Hurt:
                m_stateHandler.state = PlayerState.PlayerStateID.hurted;
                isStopHorizontalInput = true;
                break;
        }
    }

    private void Jump()
    {
        if (_data.JumpCount > 0)
        {
            m_transform.GetComponent<PlayerController>().Jump();
        }
    }

    private void Move()
    {
        m_anim.SetBool("Move", true);
    }

    private void UpdateFacingDirection()
    {
        moveDir = m_input.GetInputData<InputDataTest>().move.normalized;
        if (moveDir.x > 0)
        {
            m_facingDir = Vector2.right;
            var scale = m_transform.localScale;
            scale.x = Mathf.Abs(scale.x) * -1;
            m_transform.localScale = scale;
        }
        else if (moveDir.x < 0)
        {
            m_facingDir = Vector2.left;
            var scale = m_transform.localScale;
            scale.x = Mathf.Abs(scale.x) * 1;
            m_transform.localScale = scale;
        }
    }
    
    private void UpdateHorizontalInput()
    {
        moveDir = m_input.GetInputData<InputDataTest>().move.normalized;
        float speedMultiplier;
        
        if (moveDir.x != 0)
        {
            var t = _accelerationTimer / _data.AccelerationTime;
            speedMultiplier = _data.AccCurve.Evaluate(t);
        }
        else
        {
            var t = _decelerationTimer / _data.DecelerationTime;
            speedMultiplier = _data.DecCurve.Evaluate(t);
        }
        
        m_rig.velocity = new Vector2(speedMultiplier * m_facingDir.x * _data.MoveSpeed, m_rig.velocity.y);
    }
    
    private void Dash()
    {
        if (canDash)
        {
            m_transform.GetComponent<PlayerController>().Dash();
        }
    }
    private void NormalAttack()
    {
        if (_data.CurAttackCount <= 0) return;
        m_stateHandler.state &= ~PlayerState.PlayerStateID.attack;
        isStopHorizontalInput = true;
        // if (!_controller.IsAttack)
        // {
        //     m_anim.SetTrigger("Attack1");
        // }
        // else
        // {
        //     m_anim.SetTrigger("Combo");
        // }
        m_anim.SetTrigger("Attack1");
        _data.CurAttackCount -= 1;
    }

    public void EndAttack()
    {
        EventManager.Instance.Invoke(EventType.PlayerAttack);
        isStopHorizontalInput = false;
    }
    

    private void OnHurt()
    {
        m_stateHandler.state &= ~PlayerState.PlayerStateID.hurted;
        m_anim.SetTrigger("Hurt");
        var scale = m_transform.localScale;
        if (Mathf.Sign(scale.x) != Mathf.Sign(_controller.HitBackDir.x))
        {
            scale.x *= -1;
        }
        
        m_transform.localScale = scale;
        CoroutineRunner.Instance.InitCoroutine(GetHit());
    }

    private IEnumerator GetHit()
    {
        yield return null;

        var info = m_anim.GetCurrentAnimatorStateInfo(0);
        while (info.IsName("Hurt"))
        {
            m_rig.velocity = new Vector2(_controller.HitBackDir.x * _data.KnockbackForce, m_rig.velocity.y);
            yield return null;
            info = m_anim.GetCurrentAnimatorStateInfo(0);
        }
    }
    
    private void UpdateMoveTimer()
    {
        var input = m_input.GetInputData<InputDataTest>().move;
        if (input.x != 0f)
        {
            _accelerationTimer += Time.deltaTime;
            _decelerationTimer -= Time.deltaTime;
        }
        else
        {
            _decelerationTimer += Time.deltaTime;
            _accelerationTimer -= Time.deltaTime;
        }
        
        _accelerationTimer = Mathf.Clamp(_accelerationTimer, 0, _data.AccelerationTime);
        _decelerationTimer = Mathf.Clamp(_decelerationTimer, 0, _data.DecelerationTime);
    }

    public Vector2 FacingDir
    {
        get
        {
            return m_facingDir;
        }
        set
        {
            m_facingDir = value;
        }
    }
}
