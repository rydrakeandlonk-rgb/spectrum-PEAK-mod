using Peak.Afflictions;
using UnityEngine;

public class StatusTrigger : MonoBehaviour
{
	public float cooldown = 1f;

	public bool addStatus;

	public CharacterAfflictions.STATUSTYPE statusType;

	public float statusAmount = 0.05f;

	public bool poisonOverTime;

	public float poisonOverTimeDuration = 5f;

	public float poisonOverTimeDelay = 1f;

	public float poisonOverTimeAmountPerSecond = 0.01f;

	private float counter;

	private void Update()
	{
		counter += Time.deltaTime;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (CharacterRagdoll.TryGetCharacterFromCollider(other, out var character) && character.IsLocal && !(counter < cooldown))
		{
			counter = 0f;
			if (addStatus)
			{
				character.refs.afflictions.AddStatus(statusType, statusAmount);
			}
			if (poisonOverTime)
			{
				character.refs.afflictions.AddAffliction(new Affliction_PoisonOverTime(poisonOverTimeDuration, poisonOverTimeDelay, poisonOverTimeAmountPerSecond));
			}
		}
	}
}
