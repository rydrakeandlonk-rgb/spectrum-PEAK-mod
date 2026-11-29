using UnityEngine;

public class CharacterHeatEmission : MonoBehaviour
{
	public float radius = 1f;

	public float heatAmount = 0.05f;

	public float rate = 0.5f;

	private float counter;

	private Character character;

	private void Awake()
	{
		character = ((Component)this).GetComponentInParent<Character>();
	}

	public void Update()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).transform.position = character.refs.hip.transform.position;
		if (character.data.sinceAddedCold < 3f)
		{
			return;
		}
		counter += Time.deltaTime;
		if (counter < rate)
		{
			return;
		}
		counter = 0f;
		foreach (Character allCharacter in Character.AllCharacters)
		{
			if (Vector3.Distance(((Component)this).transform.position, allCharacter.Center) < radius)
			{
				allCharacter.refs.afflictions.SubtractStatus(CharacterAfflictions.STATUSTYPE.Cold, heatAmount);
			}
		}
	}

	private void OnDrawGizmosSelected()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(((Component)this).transform.position, radius);
	}
}
