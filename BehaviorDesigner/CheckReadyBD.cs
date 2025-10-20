using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

public class CheckReadyBD : Conditional
{
	public SharedBool ReadyBeat;
	public SharedTransform Agent;
	public SharedTransform Blackboard;
	
	private Animator _animator;
	private bool _isReadyBeat = false;
	private Blackboard _blackboard;
	private DemoBossController _controller;

	public override void OnAwake()
	{
		EventManager.Instance.AddListener(EventType.ReadyBeat, OnBeat);
		_animator = Agent.Value.GetComponent<Animator>();
		_controller = Agent.Value.GetComponent<DemoBossController>();
		_blackboard = Blackboard.Value.GetComponent<Blackboard>();
	}
	
	public override TaskStatus OnUpdate()
	{
		if (ReadyBeat.Value)
		{
			return TaskStatus.Success;
		}
		
		if (!_isReadyBeat)
		{
			return TaskStatus.Failure;
		}
		
		float distance = Vector2.Distance(_blackboard.player.transform.position, Agent.Value.position);
		if (distance > _controller.GetAttackRange())
		{
			return TaskStatus.Failure;
		}
		
		_controller.IsInvincible = true;
		ReadyBeat.Value = true;
		_animator.SetTrigger("Attack");
		_animator.SetTrigger("ReadyAttack");
		_controller.CanMove = false;
		_isReadyBeat = false;
		return TaskStatus.Success;
	}

	private void OnBeat()
	{
		_isReadyBeat = true;
	}
}