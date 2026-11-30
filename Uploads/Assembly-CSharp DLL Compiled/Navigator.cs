using UnityEngine;
using UnityEngine.AI;

public class Navigator : MonoBehaviour
{
	[HideInInspector]
	public NavMeshAgent agent;

	private Bot bot;

	private Vector3 lastReadTargetPosition;

	private void Awake()
	{
		agent = ((Component)this).GetComponent<NavMeshAgent>();
		agent.updatePosition = false;
		agent.updateRotation = false;
		bot = ((Component)this).GetComponentInParent<Bot>();
	}

	private void Start()
	{
	}

	public bool TryGetPointOnNavMeshCloseTo(Vector3 position, out NavMeshHit hit)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return NavMesh.SamplePosition(position, ref hit, 2f, 1 << NavMesh.GetAreaFromName("Walkable"));
	}

	private void Update()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		agent.nextPosition = this.bot.Center;
		Bot bot = this.bot;
		Vector3 desiredVelocity = agent.desiredVelocity;
		bot.navigationDirection_read = desiredVelocity.normalized;
		if (agent.isOnNavMesh)
		{
			this.bot.remainingNavDistance = agent.remainingDistance;
		}
		if (!(lastReadTargetPosition == this.bot.targetPos_Set) && agent.isOnNavMesh)
		{
			lastReadTargetPosition = this.bot.targetPos_Set;
			agent.SetDestination(lastReadTargetPosition);
		}
	}

	public void SetAgentVelocity(Vector3 velocity)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		agent.velocity = velocity;
	}
}
