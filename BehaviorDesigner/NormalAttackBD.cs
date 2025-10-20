using System;
using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using Action = BehaviorDesigner.Runtime.Tasks.Action;

public class NormalAttackBD : Action
{
	public SharedTransform Agent;
	public SharedTransform Blackboard;
	public SharedBool Attack1Beat;
	public SharedBool ReadyBeat;
	private Transform _agent;
	private Blackboard _blackboard;
	private DemoBossController _controller;

	private bool _isRunning;
		
	public override void OnAwake()
	{
		_agent = Agent.Value;
		_blackboard = Blackboard.Value.GetComponent<Blackboard>();
		_controller = _agent.GetComponent<DemoBossController>();
	}

	public override TaskStatus OnUpdate()
	{
		Animator animator = _agent.GetComponent<Animator>();
		if (!_isRunning)
		{
			if (!ReadyBeat.Value)
			{
				float distance = Vector2.Distance(_blackboard.player.transform.position, Agent.Value.position);
				if (distance > _controller.GetAttackRange())
				{
					return TaskStatus.Failure;
				}
				animator.SetTrigger("Attack");
			}
			
			_controller.IsInvincible = true;
			animator.SetTrigger("Attack1");
			_isRunning = true;
			_agent.GetComponent<DemoBossController>().CanMove = false;
			ReadyBeat.Value = false;
			return TaskStatus.Running;
		}
		
		var stateInfo = animator.GetCurrentAnimatorStateInfo(0);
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
		Attack1Beat.Value = false;
		_agent.GetComponent<DemoBossController>().CanMove = true;
		_controller.IsInvincible = false;
	}
}