using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

public class MoveToPlayerBD : Action
{
	public SharedTransform Blackboard;
	public SharedTransform Agent;

	private Transform _blackboard;
	private Transform _agent;
	private Rigidbody2D _rb;

	private bool _isRunning;
	private DemoBossController _controller;
	
	public override void OnAwake()
	{
		_blackboard = Blackboard.Value;
		_agent = Agent.Value;
		_controller = _agent.GetComponent<DemoBossController>();
		_rb = _agent.GetComponent<Rigidbody2D>();
	}

	public override TaskStatus OnUpdate()
	{
		_controller = _agent.GetComponent<DemoBossController>();
		if (!_controller.CanMove)
		{
			_rb.velocity = new Vector2(0, _rb.velocity.y);
			return TaskStatus.Failure;
		}
		
		Animator animator = _agent.GetComponent<Animator>();
		Vector2 playerPos = _blackboard.GetComponent<Blackboard>().player.transform.position;
		
		if (Vector2.Distance(playerPos, _agent.position) <= _controller.GetAttackRange())
		{
			animator.SetBool("Move", false);
			_rb.velocity = new Vector2(0, _rb.velocity.y);
			if (playerPos.x < _agent.position.x)
			{
				_agent.localScale = new Vector3(-Mathf.Abs(_agent.localScale.x), _agent.localScale.y, _agent.localScale.z);
			}
			else
			{
				_agent.localScale = new Vector3(Mathf.Abs(_agent.localScale.x), _agent.localScale.y, _agent.localScale.z);
			}
			return TaskStatus.Success;
		}
		
		_rb.velocity = new Vector2((playerPos - (Vector2)_agent.position).normalized.x, _rb.velocity.y) * _controller.GetSpeed();
		if (playerPos.x < _agent.position.x)
		{
			_agent.localScale = new Vector3(-Mathf.Abs(_agent.localScale.x), _agent.localScale.y, _agent.localScale.z);
		}
		else
		{
			_agent.localScale = new Vector3(Mathf.Abs(_agent.localScale.x), _agent.localScale.y, _agent.localScale.z);
		}
		animator.SetBool("Move", true);
		return TaskStatus.Running;
	}
}