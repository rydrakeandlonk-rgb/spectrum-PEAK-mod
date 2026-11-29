using System.Collections;
using UnityEngine;

public class LightCuller : MonoBehaviour
{
	private Light lightToCull;

	public float cullDistance = 50f;

	public float defaultRange;

	private void Start()
	{
		lightToCull = ((Component)this).GetComponent<Light>();
		defaultRange = lightToCull.range;
	}

	private void OnEnable()
	{
		((MonoBehaviour)this).StartCoroutine(LightCullRoutine());
	}

	private void OnDrawGizmosSelected()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireSphere(((Component)this).transform.position, cullDistance);
	}

	private IEnumerator LightCullRoutine()
	{
		yield return (object)new WaitForSeconds(Random.value);
		while (true)
		{
			if (Object.op_Implicit((Object)(object)Character.localCharacter))
			{
				bool shouldEnable = Vector3.Distance(((Component)MainCamera.instance).transform.position, ((Component)this).transform.position) < cullDistance;
				if (!((Behaviour)lightToCull).enabled & shouldEnable)
				{
					((Behaviour)lightToCull).enabled = true;
					float t = 0f;
					while (t < 1f)
					{
						t += Time.deltaTime;
						lightToCull.range = defaultRange * t;
						yield return null;
					}
				}
				if (((Behaviour)lightToCull).enabled && !shouldEnable)
				{
					float t = 0f;
					while (t < 1f)
					{
						t += Time.deltaTime;
						lightToCull.range = defaultRange * (1f - t);
						yield return null;
					}
					((Behaviour)lightToCull).enabled = false;
				}
			}
			yield return (object)new WaitForSeconds(1f);
		}
	}
}
