using UnityEngine;

namespace Peak;

public class GrowOverTime : MonoBehaviour
{
	public float startScale;

	public float endScale;

	public AnimationCurve scaleCurve;

	private float spawnedTime;

	private float maxTime;

	private void Awake()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		maxTime = scaleCurve.keys[scaleCurve.length - 1].time;
		((Component)this).transform.localScale = new Vector3(startScale, startScale, startScale);
		spawnedTime = Time.time;
	}

	private void Update()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		float num = Time.time - spawnedTime;
		if (num > maxTime)
		{
			((Component)this).transform.localScale = new Vector3(endScale, endScale, endScale);
			((Behaviour)this).enabled = false;
		}
		else
		{
			float num2 = Mathf.LerpUnclamped(startScale, endScale, scaleCurve.Evaluate(num));
			((Component)this).transform.localScale = new Vector3(num2, num2, num2);
		}
	}
}
