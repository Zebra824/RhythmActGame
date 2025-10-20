using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

public class CheckAttackRange : Conditional
{
	public SharedTransform Blackboard;
	public SharedTransform Agent;

	private Transform _agent;
	private Blackboard _blackboard;
	private DemoBossController _controller;

	public override void OnAwake()
	{
		_agent = Agent.Value;
		_blackboard = Blackboard.Value.GetComponent<Blackboard>();
		_controller = _agent.GetComponent<DemoBossController>();
	}
	
	public override TaskStatus OnUpdate()
	{
		float distance = Vector2.Distance(_blackboard.player.transform.position, _agent.position);
		if (distance <= _controller.GetAttackRange())
		{
			return TaskStatus.Success;
		}
		
		return TaskStatus.Failure;
	}
}