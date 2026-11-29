using UnityEngine;

namespace Peak;

public class LimitFrameRate : MonoBehaviour
{
	public int FrameRate = 144;

	private void Start()
	{
		Application.targetFrameRate = FrameRate;
	}

	private void OnValidate()
	{
		if (Application.isPlaying)
		{
			Application.targetFrameRate = FrameRate;
		}
	}
}
