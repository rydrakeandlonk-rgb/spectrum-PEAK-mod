using UnityEngine;

namespace Peak;

public class CutsceneAnimatedMouth : MonoBehaviour
{
	public Renderer referenceRenderer;

	private void OnEnable()
	{
		((Component)this).GetComponent<Renderer>().enabled = referenceRenderer.enabled;
	}
}
