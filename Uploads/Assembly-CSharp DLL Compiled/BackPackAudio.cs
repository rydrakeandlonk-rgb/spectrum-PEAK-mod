using UnityEngine;

public class BackPackAudio : MonoBehaviour
{
	private Backpack item;

	public SFX_Instance[] holdSFX;

	private bool hT;

	public SFX_Instance[] dropSFX;

	private bool dT;

	private void Start()
	{
		item = ((Component)this).GetComponent<Backpack>();
	}

	private void Update()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		if (!Object.op_Implicit((Object)(object)item))
		{
			return;
		}
		if (Object.op_Implicit((Object)(object)item.holderCharacter))
		{
			if (!hT)
			{
				for (int i = 0; i < holdSFX.Length; i++)
				{
					holdSFX[i].Play(((Component)this).transform.position);
				}
				hT = true;
			}
		}
		else
		{
			hT = false;
		}
		if (item.rig.useGravity)
		{
			if (!dT)
			{
				for (int j = 0; j < dropSFX.Length; j++)
				{
					dropSFX[j].Play(((Component)this).transform.position);
				}
			}
			dT = true;
		}
		else
		{
			dT = false;
		}
	}
}
