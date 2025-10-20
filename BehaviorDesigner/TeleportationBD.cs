using UnityEngine;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;

public class TeleportationBD : Action
{
	public SharedTransform Blackboard;
	public SharedTransform Agent;
	public SharedBool TeleportBeat;
	public float coolDown;
	public float distanceToPlayer;

	private Blackboard _blackboard;
	private Transform _agent;
	private float _cdTimer;
	
	public override void OnAwake()
	{
		_blackboard = Blackboard.Value.GetComponent<Blackboard>();
		_agent = Agent.Value;
	}

	public override TaskStatus OnUpdate()
	{
		_cdTimer += Time.fixedDeltaTime;
		if (_cdTimer < coolDown)
		{
			TeleportBeat.Value = false;
			return TaskStatus.Failure;
		}

		_cdTimer = 0f;
		var movement = (MovementTest)_blackboard.player.GetComponent<PlayerController>().movement;
		Vector2 dir = movement.FacingDir;
		Vector3 scale = _agent.transform.localScale;
		scale.x = Mathf.Abs(scale.x) * -dir.x;
		_agent.transform.localScale = scale;
		_agent.transform.position = new Vector3(-dir.x * distanceToPlayer + _blackboard.player.transform.position.x,
			_agent.transform.position.y);
		
		Vector3 playerPos = _blackboard.player.transform.position;
		if (playerPos.x < _agent.position.x)
		{
			_agent.localScale = new Vector3(-Mathf.Abs(_agent.localScale.x), _agent.localScale.y, _agent.localScale.z);
		}
		else
		{
			_agent.localScale = new Vector3(Mathf.Abs(_agent.localScale.x), _agent.localScale.y, _agent.localScale.z);
		}

		TeleportBeat.Value = false;
		return TaskStatus.Success;
	}
}