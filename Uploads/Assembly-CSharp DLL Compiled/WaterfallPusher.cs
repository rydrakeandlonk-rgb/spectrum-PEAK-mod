using UnityEngine;

public class WaterfallPusher : MonoBehaviour
{
	public float fallTime = 0.5f;

	public float knockback = 25f;

	public float downwardKnockback = 25f;

	public float cooldown = 1f;

	private float cooldownTimer;

	public SFX_PlayOneShot sfx;

	private void OnTriggerEnter(Collider other)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		if (CharacterRagdoll.TryGetCharacterFromCollider(other, out var character) && character.IsLocal && Time.time > cooldown + cooldownTimer)
		{
			if (fallTime > 0f)
			{
				character.Fall(fallTime);
			}
			cooldownTimer = Time.time;
			sfx.Play();
			GamefeelHandler.instance.AddPerlinShake(30f, 0.8f, 20f);
			Vector3 val = character.Center - ((Component)this).transform.position;
			Vector3 normalized = val.normalized;
			normalized.y = 0f;
			Vector3 val2 = normalized * knockback;
			Vector3 val3 = Vector3.down * downwardKnockback;
			character.AddForce(val2 + val3, 0.7f, 1.3f);
		}
	}
}
