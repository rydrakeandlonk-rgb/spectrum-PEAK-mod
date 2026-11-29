using UnityEngine;

public class BasketballHoop : MonoBehaviour
{
	public Animator anim;

	public ParticleSystem confetti;

	public SFX_PlayOneShot success;

	private float lastScoredTime;

	private Rigidbody ballRb;

	private void OnTriggerEnter(Collider other)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)other.attachedRigidbody != (Object)null)
		{
			Item component = ((Component)other.attachedRigidbody).GetComponent<Item>();
			if ((Object)(object)component != (Object)null && component.transform.position.y > ((Component)this).transform.position.y)
			{
				ballRb = other.attachedRigidbody;
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)other.attachedRigidbody != (Object)null && (Object)(object)other.attachedRigidbody == (Object)(object)ballRb && other.attachedRigidbody.linearVelocity.y < 0f && ((Component)ballRb).transform.position.y < ((Component)this).transform.position.y && (Object)(object)((Component)other.attachedRigidbody).GetComponent<Item>() != (Object)null && Time.time > lastScoredTime + 2f)
		{
			ballRb = null;
			confetti.Play();
			success.Play();
			anim.SetTrigger("Score");
			lastScoredTime = Time.time;
		}
	}
}
