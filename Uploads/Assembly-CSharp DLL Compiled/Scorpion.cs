using Peak.Afflictions;
using UnityEngine;

public class Scorpion : Mob
{
	public float totalPoisonTime = 10f;

	protected override void InflictAttack(Character character)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if (character.IsLocal)
		{
			float num = 1f - character.refs.afflictions.statusSum;
			float num2 = Mathf.Max(0.5f, num + 0.05f);
			character.refs.afflictions.AddStatus(CharacterAfflictions.STATUSTYPE.Poison, 0.025f);
			character.refs.afflictions.AddAffliction(new Affliction_PoisonOverTime(totalPoisonTime, 0f, num2 / totalPoisonTime));
			character.AddForceAtPosition(500f * mesh.forward, ((Component)this).transform.position, 2f);
		}
	}
}
