using UnityEngine;

public class InjurySphere : MonoBehaviour
{
	public bool isHealing;

	private void Start()
	{
	}

	private void Update()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (Vector3.Distance(Character.localCharacter.data.groundPos, ((Component)this).transform.position) < ((Component)this).transform.localScale.x / 2f)
		{
			if (isHealing)
			{
				Character.localCharacter.refs.afflictions.SubtractStatus(CharacterAfflictions.STATUSTYPE.Injury, Time.deltaTime * 0.2f);
			}
			else
			{
				Character.localCharacter.refs.afflictions.AddStatus(CharacterAfflictions.STATUSTYPE.Injury, Time.deltaTime * 0.2f);
			}
		}
	}
}
