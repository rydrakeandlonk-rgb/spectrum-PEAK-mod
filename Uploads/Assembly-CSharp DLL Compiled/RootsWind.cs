using UnityEngine;

public class RootsWind : MonoBehaviour
{
	public static RootsWind instance;

	public WindChillZone windZone;

	private void Awake()
	{
		instance = this;
	}
}
