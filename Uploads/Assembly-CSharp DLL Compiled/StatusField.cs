using Peak;
using UnityEngine;

public class StatusField : StatusFieldBase
{
	public bool tickBased;

	public float timeBetweenTicks;

	public float radius;

	public bool respectScale;

	private float tick;

	public override bool CharacterInField(Character c)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		float num = (respectScale ? (radius * ((Component)this).transform.lossyScale.x) : radius);
		return Vector3.Distance(c.Center, ((Component)this).transform.position) <= num;
	}

	public override void TickStatus()
	{
		if (tickBased)
		{
			tick += Time.deltaTime;
			if (tick >= timeBetweenTicks)
			{
				IncreaseStatus(statusAmountPerSecond * timeBetweenTicks);
				tick = 0f;
			}
		}
		else
		{
			base.TickStatus();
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
