using UnityEngine;

namespace Peak;

public class AddCinematicScreenShake : MonoBehaviour
{
	public CinematicScreenShake cinematicScreenShake;

	public float addForce;

	private void FixedUpdate()
	{
		cinematicScreenShake.shake += addForce;
	}
}
