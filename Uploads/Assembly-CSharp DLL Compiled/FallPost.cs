using UnityEngine;
using UnityEngine.Rendering;

public class FallPost : MonoBehaviour
{
	private Volume vol;

	private void Start()
	{
		vol = ((Component)this).GetComponent<Volume>();
	}

	private void Update()
	{
		if (!((Object)(object)Character.localCharacter == (Object)null))
		{
			((Behaviour)vol).enabled = vol.weight > 0.0001f;
			if (Character.localCharacter.data.fallSeconds > 0f && !Character.localCharacter.refs.movement.rocketActive)
			{
				vol.weight = Mathf.Lerp(vol.weight, 1f, Time.deltaTime);
			}
			else
			{
				vol.weight = Mathf.Lerp(vol.weight, 0f, Time.deltaTime);
			}
		}
	}
}
