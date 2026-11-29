using UnityEngine;

public class ClimbSFX : MonoBehaviour
{
	private Character character;

	public GameObject ropeOn;

	public GameObject ropeOff;

	private bool rToggle;

	public GameObject surfaceOn;

	public GameObject surfaceOff;

	public GameObject surfaceOnHeavy;

	private bool sToggle;

	private void Start()
	{
		character = ((Component)((Component)this).transform.root).GetComponent<Character>();
	}

	private void Update()
	{
		if (!Object.op_Implicit((Object)(object)character))
		{
			return;
		}
		if (!character.data.isClimbing && sToggle)
		{
			sToggle = false;
			surfaceOff.SetActive(true);
			surfaceOnHeavy.SetActive(false);
			surfaceOn.SetActive(false);
		}
		if (character.data.isClimbing && !sToggle)
		{
			sToggle = true;
			surfaceOn.SetActive(true);
			if (character.data.avarageVelocity.y <= -6f)
			{
				surfaceOnHeavy.SetActive(true);
			}
			surfaceOff.SetActive(false);
		}
		if (!character.data.isRopeClimbing && rToggle)
		{
			rToggle = false;
			ropeOff.SetActive(true);
			ropeOn.SetActive(false);
		}
		if (character.data.isRopeClimbing && !rToggle)
		{
			rToggle = true;
			ropeOn.SetActive(true);
			ropeOff.SetActive(false);
		}
	}
}
