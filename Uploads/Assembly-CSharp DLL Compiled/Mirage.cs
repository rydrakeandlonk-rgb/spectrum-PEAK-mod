using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class Mirage : MonoBehaviour
{
	[FormerlySerializedAs("particleSystem")]
	public ParticleSystem ps;

	public RenderTexture rt;

	private ParticleSystemRenderer psr;

	public bool hideObjects;

	public GameObject[] objectsToHide;

	public float hideDelay;

	public float fadeDistance = 10f;

	private List<Vector4> customData = new List<Vector4>();

	public bool hasFaded;

	public void fadeMirage()
	{
		if (Application.isPlaying)
		{
			MirageManager.instance.sampleCamera();
		}
		ps.Play();
		setParticleData();
		if (hideObjects)
		{
			((MonoBehaviour)this).StartCoroutine(HideObject());
		}
		hasFaded = true;
	}

	private IEnumerator HideObject()
	{
		yield return (object)new WaitForSeconds(hideDelay);
		for (int i = 0; i < objectsToHide.Length; i++)
		{
			objectsToHide[i].SetActive(false);
		}
	}

	private void setParticleData()
	{
		((MonoBehaviour)this).StartCoroutine(particleDataRoutine());
		IEnumerator particleDataRoutine()
		{
			yield return (object)new WaitForEndOfFrame();
			ps.GetCustomParticleData(customData, (ParticleSystemCustomData)0);
			Particle[] array = new Particle[ps.particleCount];
			ps.GetParticles(array);
			for (int i = 0; i < array.Length; i++)
			{
				Vector3 val = MainCamera.instance.cam.WorldToScreenPoint(array[i].position);
				customData[i] = new Vector4(val.x / (float)Screen.width, val.y / (float)Screen.height, 0f, 1f);
			}
			ps.SetCustomParticleData(customData, (ParticleSystemCustomData)0);
		}
	}

	public void AssignRT(RenderTexture texture)
	{
		((Renderer)((Component)ps).GetComponent<ParticleSystemRenderer>()).material.SetTexture("_MainTex", (Texture)(object)texture);
	}

	private void Start()
	{
		psr = ((Component)ps).GetComponent<ParticleSystemRenderer>();
	}

	private void Update()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)Character.observedCharacter == (Object)null) && Vector3.Distance(Character.observedCharacter.Center, ((Component)this).transform.position) < fadeDistance && !hasFaded)
		{
			fadeMirage();
		}
	}

	private void OnDrawGizmosSelected()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.DrawWireSphere(((Component)this).transform.position, fadeDistance);
	}
}
