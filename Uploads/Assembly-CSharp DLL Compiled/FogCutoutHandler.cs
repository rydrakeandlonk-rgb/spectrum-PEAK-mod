using System.Collections;
using UnityEngine;

public class FogCutoutHandler : MonoBehaviour
{
	public FogCutoutZone[] cutoutZones;

	private FogCutoutZone currentCutoutZone;

	public int index;

	public float fadeTime = 1f;

	public void debugCurrentCutoutZone()
	{
		setFogCutoutZone(index);
	}

	private void OnEnable()
	{
		setFogCutoutZone(0);
	}

	private void Update()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)Character.localCharacter) && Character.localCharacter.Center.z > ((Component)currentCutoutZone).transform.position.z + currentCutoutZone.transitionPoint && index < cutoutZones.Length)
		{
			setFogCutoutZone(index);
			index++;
		}
	}

	public void setFogCutoutZone(int zone)
	{
		((MonoBehaviour)this).StartCoroutine(changeZoneRoutine());
		currentCutoutZone = cutoutZones[zone];
		IEnumerator changeZoneRoutine()
		{
			float normalizedTime = 0f;
			while (normalizedTime < 1f)
			{
				float num = 0f;
				if ((Object)(object)currentCutoutZone != (Object)null)
				{
					num = currentCutoutZone.amount;
				}
				normalizedTime += Time.deltaTime / fadeTime;
				float num2 = Mathf.Lerp(num, 0f, normalizedTime);
				Shader.SetGlobalFloat("FogCutoutAmount", num2);
				yield return null;
			}
			if (zone < cutoutZones.Length)
			{
				normalizedTime = 0f;
				Shader.SetGlobalVector("FogCutoutPosition", Vector4.op_Implicit(((Component)cutoutZones[zone]).transform.position));
				Shader.SetGlobalFloat("FogCutoutMin", cutoutZones[zone].min);
				Shader.SetGlobalFloat("FogCutoutMax", cutoutZones[zone].max);
				while (normalizedTime < 1f)
				{
					normalizedTime += Time.deltaTime / fadeTime;
					float num3 = Mathf.Lerp(0f, cutoutZones[zone].amount, normalizedTime);
					Shader.SetGlobalFloat("FogCutoutAmount", num3);
					yield return null;
				}
			}
		}
	}
}
