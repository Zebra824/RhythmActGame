using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputTest : InputBase
{
    private InputDataTest m_inputT;
    public InputAction move;
    public InputAction jump;
    public InputAction attack;
    public InputAction dash;

    public InputTest(InvokerBase invoker, InputActionAsset asset) : base(invoker, asset)
    {
        m_inputT = GetInputData<InputDataTest>();
        Init();
    }

    private void Init()
    {
        var playerMap = m_actionAsset.FindActionMap("GamePlay");
        move = m_actionAsset.FindAction("Move");
        jump = m_actionAsset.FindAction("Jump");
        attack = m_actionAsset.FindAction("Attack");
        dash = m_actionAsset.FindAction("Dash");

        playerMap.Enable();
        move.Enable();
        jump.Enable();
        attack.Enable();
        dash.Enable();

        move.performed += OnMove;
        move.canceled += OnMoveCanceled;
        jump.started += OnJumpStarted;
        jump.canceled += OnJumpCanceled;
        attack.started += OnAttackStarted;
        attack.canceled += OnAttackCanceled;
        dash.started += OnDashStarted;
        dash.canceled += OnDashCanceled;
    }

    protected override void OnDisable()
    {
        move.performed -= OnMove;
        move.canceled -= OnMoveCanceled;
        jump.started -= OnJumpStarted;
        jump.canceled -= OnJumpCanceled;
        attack.started -= OnAttackStarted;
        attack.canceled -= OnAttackCanceled;
        dash.started -= OnDashStarted;
        dash.canceled -= OnDashCanceled;
    }

    protected override void OnUpdate()
    {
        if (jump.ReadValue<float>() > 0f)
        {
            m_inputT.isJumpKeyPressed = true;
        }
    }

    protected override void SendCommand()
    {

    }

    private void OnMove(InputAction.CallbackContext ctx)
    {
        m_inputT.move = ctx.ReadValue<Vector2>();
        if (m_inputT.move.x > 0)
        {
            m_invoker.InputCommand("D");
        }
        else if (m_inputT.move.x < 0)
        {
            m_invoker.InputCommand("A");
        }
    }
    private void OnMoveCanceled(InputAction.CallbackContext _)
    {
        m_inputT.move = Vector2.zero;
        m_invoker.InputCommand("N");
    }
    private void OnJumpStarted(InputAction.CallbackContext ctx)
    {
        m_inputT.isJump = true;
        m_invoker.InputCommand("K");
    }

    private void OnJumpCanceled(InputAction.CallbackContext _)
    {
        m_inputT.isJump = false; 
        m_inputT.isJumpKeyPressed = false;
        //m_inputT.alreadyJump = false;
    }
    private void OnAttackStarted(InputAction.CallbackContext ctx)
    {
        m_invoker.InputCommand("J");
        m_inputT.isAttack = true;
    }
    private void OnAttackCanceled(InputAction.CallbackContext _) => m_inputT.isAttack = false;
    private void OnDashStarted(InputAction.CallbackContext ctx)
    {
        m_invoker.InputCommand("L");
        m_inputT.isDash = true;
    }
    private void OnDashCanceled(InputAction.CallbackContext _) => m_inputT.isDash = false;
}
