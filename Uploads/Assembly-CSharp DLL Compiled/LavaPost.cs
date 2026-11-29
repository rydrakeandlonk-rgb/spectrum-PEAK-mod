using System.Collections;
using UnityEngine;

public class LavaPost : MonoBehaviour
{
	private static readonly int LavaAlpha = Shader.PropertyToID("LavaAlpha");

	private static readonly int LavaHeight = Shader.PropertyToID("LavaHeight");

	private static readonly int LavaStart = Shader.PropertyToID("LavaStart");

	private MeshRenderer rend;

	public Transform lava1;

	public Transform lava2;

	private float lava1Height;

	private float lava2Height;

	public Transform thresholdTransform;

	public Transform lavaFadeIn;

	public Transform lavaStart;

	private float alpha;

	private bool firstIsActive;

	private float currentLavaHeight;

	private float lastLavaHeight;

	private bool blending;

	private void Start()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		rend = ((Component)this).GetComponent<MeshRenderer>();
		Shader.SetGlobalFloat(LavaAlpha, 0f);
		lava1Height = lava1.position.y;
		lava2Height = lava2.position.y;
		currentLavaHeight = lava1Height;
		lastLavaHeight = lava2Height;
	}

	private void LateUpdate()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)lava1 == (Object)null)
		{
			return;
		}
		bool flag = ((Component)MainCamera.instance).transform.position.z < thresholdTransform.position.z;
		if (firstIsActive != flag)
		{
			alpha = Mathf.MoveTowards(alpha, 0f, Time.deltaTime);
			if (alpha < 0.001f)
			{
				firstIsActive = flag;
			}
		}
		else
		{
			alpha = Mathf.MoveTowards(alpha, 1f, Time.deltaTime);
		}
		float num = (firstIsActive ? lava1Height : lava2Height);
		if (lastLavaHeight != num)
		{
			lastLavaHeight = num;
			((MonoBehaviour)this).StopAllCoroutines();
			((MonoBehaviour)this).StartCoroutine(lavaMove(num));
		}
		if (!blending)
		{
			float num2 = (firstIsActive ? lava1.position.y : lava2.position.y);
			Shader.SetGlobalFloat(LavaHeight, num2);
		}
		if (((Component)MainCamera.instance).transform.position.z < lavaFadeIn.position.z)
		{
			((Renderer)rend).enabled = false;
		}
		else
		{
			((Renderer)rend).enabled = true;
		}
		Shader.SetGlobalFloat(LavaStart, lavaStart.position.z);
	}

	public IEnumerator lavaMove(float newLavaHeight)
	{
		blending = true;
		float normalizedTime = 0f;
		while (normalizedTime < 1f)
		{
			currentLavaHeight = Mathf.Lerp(currentLavaHeight, newLavaHeight, normalizedTime / 3f);
			Shader.SetGlobalFloat(LavaHeight, currentLavaHeight);
			normalizedTime += Time.deltaTime;
			yield return null;
		}
		blending = false;
	}
}
