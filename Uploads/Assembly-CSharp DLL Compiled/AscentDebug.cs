using UnityEngine;

public class AscentDebug : MonoBehaviour
{
	public int testAscent;

	private void Awake()
	{
		Ascents.currentAscent = testAscent;
	}
}
