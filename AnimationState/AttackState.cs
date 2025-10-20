using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackState : StateMachineBehaviour
{
    private PlayerController _controller;
    private MovementTest _movement;
    private Rigidbody2D _rigidbody;
    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (_controller == null)
        {
            _controller = animator.GetComponent<PlayerController>();
            _movement = (MovementTest) _controller.movement;
            _rigidbody = animator.GetComponent<Rigidbody2D>();
        }
        
        _movement.isStopHorizontalInput = true;
        _rigidbody.velocity = new Vector2(0, _rigidbody.velocity.y);
        _controller.IsAttack = true;
    }

    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        _movement.isStopHorizontalInput = false;
        _controller.IsAttack = false;
        _controller.IsInvincible = false;
        animator.ResetTrigger("Attack1");
        animator.ResetTrigger("Combo");
    }
}
