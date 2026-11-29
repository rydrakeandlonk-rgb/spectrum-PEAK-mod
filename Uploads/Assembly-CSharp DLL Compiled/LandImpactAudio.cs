using UnityEngine;

public class LandImpactAudio : MonoBehaviour
{
	private Character character;

	public float impactVelocity;

	private float yVel;

	private float storeYVel;

	private float prevY;

	private bool t;

	public GameObject impactSmall;

	public GameObject impactMedium;

	public GameObject impactHeavy;

	public GameObject impactGiant;

	private void Start()
	{
		character = ((Component)((Component)this).transform.root).GetComponent<Character>();
	}

	private void Update()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		yVel = ((Component)this).transform.position.y - prevY;
		prevY = ((Component)this).transform.position.y;
		if (yVel < -0.025f)
		{
			storeYVel = yVel;
		}
		if (yVel > 0.025f)
		{
			storeYVel = 0f;
		}
		impactVelocity = storeYVel;
		if (!t && character.data.isGrounded)
		{
			if (impactVelocity < -0.3f && !t)
			{
				if (Object.op_Implicit((Object)(object)impactGiant))
				{
					Object.Instantiate<GameObject>(impactGiant, ((Component)this).transform.position, ((Component)this).transform.rotation);
				}
				t = true;
			}
			if (impactVelocity < -0.2f && !t)
			{
				impactHeavy.SetActive(true);
				t = true;
			}
			if (impactVelocity < -0.1f && !t)
			{
				impactMedium.SetActive(true);
				t = true;
			}
			if (impactVelocity < -0.05f && !t)
			{
				impactSmall.SetActive(true);
				t = true;
			}
			storeYVel = 0f;
		}
		if (character.data.isGrounded)
		{
			storeYVel = 0f;
		}
		if (!character.data.isGrounded)
		{
			t = false;
			impactHeavy.SetActive(false);
			impactMedium.SetActive(false);
			impactSmall.SetActive(false);
		}
	}
}
