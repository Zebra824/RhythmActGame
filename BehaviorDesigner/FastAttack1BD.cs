using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

public class FastAttack1BD : Action
{
	public SharedTransform Agent;
	public SharedBool FastAttack1Beat;
	private DemoBossController _controller;
	private Animator _animator;
	private bool _isRunning;
	
	public override void OnAwake()
	{
		_controller = Agent.Value.GetComponent<DemoBossController>();
		_animator = Agent.Value.GetComponent<Animator>();
	}

	public override TaskStatus OnUpdate()
	{
		if (!_isRunning)
		{
			_animator.SetTrigger("Attack");
			_animator.SetTrigger("Fast1"); 
			_isRunning = true;
			_controller.CanMove = false;
			return TaskStatus.Running;
		}
		
		var stateInfo = _animator.GetCurrentAnimatorStateInfo(0);
		if (stateInfo.IsName("Attack1"))
		{
			if (stateInfo.normalizedTime < 1.0f)
			{
				return TaskStatus.Running;
			}
			
			OnNodeEnd();
			return TaskStatus.Success;
		}
		
		OnNodeEnd();
		return TaskStatus.Failure;
	}
	
	private void OnNodeEnd()
	{
		_isRunning = false;
		FastAttack1Beat.Value = false;
		_controller.CanMove = true;
	}
}