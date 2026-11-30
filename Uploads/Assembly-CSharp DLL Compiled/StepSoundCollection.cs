using UnityEngine;

public class StepSoundCollection : MonoBehaviour
{
	public SFX_Instance[] stepDefault;

	public SFX_Instance[] beachSand;

	public SFX_Instance[] beachRock;

	public SFX_Instance[] jungleGrass;

	public SFX_Instance[] jungleRock;

	public SFX_Instance[] iceSnow;

	public SFX_Instance[] iceRock;

	public SFX_Instance[] metal;

	public SFX_Instance[] wood;

	public SFX_Instance[] volcanoRock;

	public SFX_Instance[] water;

	public void PlayStep(Vector3 pos, int index, AudioSource sourceOverride = null)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		if (index == 0)
		{
			for (int i = 0; i < stepDefault.Length; i++)
			{
				if (Object.op_Implicit((Object)(object)sourceOverride))
				{
					stepDefault[i].PlayFromSource(pos, sourceOverride);
				}
				else
				{
					stepDefault[i].Play(pos);
				}
			}
		}
		if (index == 1)
		{
			for (int j = 0; j < beachSand.Length; j++)
			{
				if (Object.op_Implicit((Object)(object)sourceOverride))
				{
					beachSand[j].PlayFromSource(pos, sourceOverride);
				}
				else
				{
					beachSand[j].Play(pos);
				}
			}
		}
		if (index == 2)
		{
			for (int k = 0; k < beachRock.Length; k++)
			{
				if (Object.op_Implicit((Object)(object)sourceOverride))
				{
					beachRock[k].PlayFromSource(pos, sourceOverride);
				}
				else
				{
					beachRock[k].Play(pos);
				}
			}
		}
		if (index == 3)
		{
			for (int l = 0; l < jungleGrass.Length; l++)
			{
				if (Object.op_Implicit((Object)(object)sourceOverride))
				{
					jungleGrass[l].PlayFromSource(pos, sourceOverride);
				}
				else
				{
					jungleGrass[l].Play(pos);
				}
			}
		}
		if (index == 4)
		{
			for (int m = 0; m < jungleRock.Length; m++)
			{
				if (Object.op_Implicit((Object)(object)sourceOverride))
				{
					jungleRock[m].PlayFromSource(pos, sourceOverride);
				}
				else
				{
					jungleRock[m].Play(pos);
				}
			}
		}
		if (index == 5)
		{
			for (int n = 0; n < iceSnow.Length; n++)
			{
				if (Object.op_Implicit((Object)(object)sourceOverride))
				{
					iceSnow[n].PlayFromSource(pos, sourceOverride);
				}
				else
				{
					iceSnow[n].Play(pos);
				}
			}
		}
		if (index == 6)
		{
			for (int num = 0; num < iceRock.Length; num++)
			{
				if (Object.op_Implicit((Object)(object)sourceOverride))
				{
					iceRock[num].PlayFromSource(pos, sourceOverride);
				}
				else
				{
					iceRock[num].Play(pos);
				}
			}
		}
		if (index == 7)
		{
			for (int num2 = 0; num2 < metal.Length; num2++)
			{
				if (Object.op_Implicit((Object)(object)sourceOverride))
				{
					metal[num2].PlayFromSource(pos, sourceOverride);
				}
				else
				{
					metal[num2].Play(pos);
				}
			}
		}
		if (index == 8)
		{
			for (int num3 = 0; num3 < wood.Length; num3++)
			{
				if (Object.op_Implicit((Object)(object)sourceOverride))
				{
					wood[num3].PlayFromSource(pos, sourceOverride);
				}
				else
				{
					wood[num3].Play(pos);
				}
			}
		}
		if (index == 9)
		{
			for (int num4 = 0; num4 < volcanoRock.Length; num4++)
			{
				if (Object.op_Implicit((Object)(object)sourceOverride))
				{
					volcanoRock[num4].PlayFromSource(pos, sourceOverride);
				}
				else
				{
					volcanoRock[num4].Play(pos);
				}
			}
		}
		if (index != 10)
		{
			return;
		}
		for (int num5 = 0; num5 < water.Length; num5++)
		{
			if (Object.op_Implicit((Object)(object)sourceOverride))
			{
				water[num5].PlayFromSource(pos, sourceOverride);
			}
			else
			{
				water[num5].Play(pos);
			}
		}
	}
}
