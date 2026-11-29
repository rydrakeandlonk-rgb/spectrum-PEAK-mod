using UnityEngine;

public class CitadelAmbience : MonoBehaviour
{
	public static CitadelAmbience instance;

	private void Awake()
	{
		instance = this;
	}
}
