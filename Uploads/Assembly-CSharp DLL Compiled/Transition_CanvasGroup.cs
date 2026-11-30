using System.Collections;
using UnityEngine;

public class Transition_CanvasGroup : Transition
{
	private CanvasGroup gr;

	public float inSpeed = 1f;

	public AnimationCurve inCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	public float outSpeed = 1f;

	public AnimationCurve outCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

	private void Awake()
	{
		gr = ((Component)this).GetComponent<CanvasGroup>();
	}

	public override IEnumerator TransitionIn(float speed = 1f)
	{
		float c = 0f;
		float t = inCurve.keys[inCurve.keys.Length - 1].time;
		while (c < t)
		{
			c += Time.unscaledDeltaTime * speed * inSpeed;
			gr.alpha = inCurve.Evaluate(c);
			yield return null;
		}
	}

	public override IEnumerator TransitionOut(float speed = 1f)
	{
		float c = 0f;
		float t = outCurve.keys[outCurve.keys.Length - 1].time;
		while (c < t)
		{
			c += Time.unscaledDeltaTime * speed * outSpeed;
			gr.alpha = outCurve.Evaluate(c);
			yield return null;
		}
	}
}
