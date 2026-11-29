using UnityEngine;

public class ItemImpactSFX : MonoBehaviour
{
	public float vel;

	private Rigidbody rig;

	private Item item;

	public float velMult = 1f;

	public SFX_Instance[] impact;

	public bool disallowInHands;

	private void Start()
	{
		rig = ((Component)this).GetComponent<Rigidbody>();
		item = ((Component)this).GetComponent<Item>();
	}

	private void Update()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)rig) && !rig.isKinematic)
		{
			vel = Mathf.Lerp(vel, Vector3.SqrMagnitude(rig.linearVelocity) * velMult, 10f * Time.deltaTime);
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		if (!Object.op_Implicit((Object)(object)rig))
		{
			return;
		}
		if (Object.op_Implicit((Object)(object)item))
		{
			if (!Object.op_Implicit((Object)(object)item.holderCharacter))
			{
				if (vel > 4f)
				{
					for (int i = 0; i < impact.Length; i++)
					{
						impact[i].Play(((Component)this).transform.position);
					}
				}
			}
			else if (vel > 36f && !disallowInHands)
			{
				for (int j = 0; j < impact.Length; j++)
				{
					impact[j].Play(((Component)this).transform.position);
				}
			}
		}
		if (!Object.op_Implicit((Object)(object)item) && !Object.op_Implicit((Object)(object)collision.rigidbody) && vel > 64f)
		{
			for (int k = 0; k < impact.Length; k++)
			{
				impact[k].Play(((Component)this).transform.position);
			}
		}
		vel = 0f;
	}
}
