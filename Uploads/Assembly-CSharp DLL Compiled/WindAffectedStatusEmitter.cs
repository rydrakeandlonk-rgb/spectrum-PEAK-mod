using UnityEngine;

public class WindAffectedStatusEmitter : StatusEmitter
{
	public float extraWindDisableTime = 2f;

	private float lastDisabledByWind;

	private void FixedUpdate()
	{
		if (Object.op_Implicit((Object)(object)RootsWind.instance))
		{
			if (RootsWind.instance.windZone.windActive)
			{
				lastDisabledByWind = Time.fixedTime;
				emitterDisabledByWind = true;
			}
			else
			{
				emitterDisabledByWind = Time.time <= lastDisabledByWind + extraWindDisableTime;
			}
		}
		else
		{
			emitterDisabledByWind = false;
		}
	}
}
