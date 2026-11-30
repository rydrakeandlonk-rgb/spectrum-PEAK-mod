using System.Collections;
using UnityEngine;

public class Transition_Shader : Transition
{
	private MeshRenderer rend;

	private Material mat;

	public float inSpeed = 1f;

	public AnimationCurve inCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	public float outSpeed = 1f;

	public AnimationCurve outCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

	private void Awake()
	{
		rend = ((Component)this).GetComponent<MeshRenderer>();
		mat = Object.Instantiate<Material>(((Renderer)rend).sharedMaterial);
		((Renderer)rend).sharedMaterial = mat;
	}

	public override IEnumerator TransitionIn(float speed = 1f)
	{
		float c = 0f;
		float t = inCurve.keys[inCurve.keys.Length - 1].time;
		while (c < t)
		{
			c += Time.unscaledDeltaTime * speed * inSpeed;
			mat.SetFloat("_Progress", c);
			mat.SetInt("_In", 1);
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
			mat.SetFloat("_Progress", c);
			mat.SetInt("_In", 0);
			yield return null;
		}
	}
}
