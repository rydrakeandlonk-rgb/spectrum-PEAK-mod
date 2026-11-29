using UnityEngine;
using Zorro.Core;

public class DispelFogField : MonoBehaviour
{
	public float innerRadius = 7.5f;

	public float outerRadius = 12.5f;

	private float lastEnteredTime;

	private bool inflicting;

	private void OnDrawGizmosSelected()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireSphere(((Component)this).transform.position, innerRadius);
		Gizmos.color = Color.blue;
		Gizmos.DrawWireSphere(((Component)this).transform.position, outerRadius);
	}

	private void Start()
	{
		if (!Object.op_Implicit((Object)(object)Singleton<OrbFogHandler>.Instance))
		{
			((Behaviour)this).enabled = false;
		}
	}

	public void OnDisable()
	{
		if (Object.op_Implicit((Object)(object)Singleton<OrbFogHandler>.Instance))
		{
			Singleton<OrbFogHandler>.Instance.dispelFogAmount = 0f;
		}
	}

	public void Update()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		float num = Vector3.Distance(Character.observedCharacter.Center, ((Component)this).transform.position);
		if (Object.op_Implicit((Object)(object)Character.observedCharacter) && num <= outerRadius)
		{
			Singleton<OrbFogHandler>.Instance.dispelFogAmount = Mathf.InverseLerp(outerRadius, innerRadius, num);
		}
		else
		{
			Singleton<OrbFogHandler>.Instance.dispelFogAmount = 0f;
		}
	}
}
