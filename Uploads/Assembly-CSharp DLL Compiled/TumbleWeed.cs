using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class TumbleWeed : MonoBehaviour
{
	private Rigidbody rig;

	public float rollForce;

	public float collisionForce;

	private float maxAngle;

	private PhotonView photonView;

	private float originalScale = 1f;

	public float powerMultiplier = 0.035f;

	public bool testFullPower;

	private List<Character> ignored = new List<Character>();

	private void Start()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		photonView = ((Component)this).GetComponent<PhotonView>();
		rig = ((Component)this).GetComponent<Rigidbody>();
		maxAngle = Mathf.Lerp(50f, 180f, Mathf.Pow(Random.value, 5f));
		rollForce *= Mathf.Lerp(0.5f, 1f, Mathf.Pow(Random.value, 2f));
		originalScale = ((Component)this).transform.localScale.x;
	}

	private void FixedUpdate()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (photonView.IsMine)
		{
			Vector3 val = -Vector3.right;
			Character target = GetTarget();
			if (Object.op_Implicit((Object)(object)target))
			{
				Vector3 val2 = target.Center - ((Component)this).transform.position;
				val = val2.normalized;
			}
			rig.AddForce(val * rollForce, (ForceMode)5);
		}
	}

	private Character GetTarget()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		float num = 90000f;
		Character result = null;
		Vector3 position = ((Component)this).transform.position;
		foreach (Character allCharacter in Character.AllCharacters)
		{
			if (!(Vector3.Angle(-Vector3.right, allCharacter.Center - position) > maxAngle))
			{
				float num2 = Vector3.SqrMagnitude(allCharacter.Center - position);
				if (num2 < num)
				{
					num = num2;
					result = allCharacter;
				}
			}
		}
		return result;
	}

	public void OnCollisionEnter(Collision collision)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		Character componentInParent = collision.gameObject.GetComponentInParent<Character>();
		if (!Object.op_Implicit((Object)(object)componentInParent) || !componentInParent.IsLocal || ignored.Contains(componentInParent))
		{
			return;
		}
		((MonoBehaviour)this).StartCoroutine(IgnoreTarget(componentInParent));
		float num = ((Component)this).transform.localScale.x / originalScale;
		if (originalScale == 0f)
		{
			num = 1f;
		}
		num = Mathf.Clamp01(num);
		Vector3 linearVelocity = rig.linearVelocity;
		float num2 = Mathf.Clamp01(linearVelocity.magnitude * num * powerMultiplier);
		if (testFullPower)
		{
			num2 = 1f;
		}
		if (!(num2 < 0.2f))
		{
			componentInParent.Fall(2f * num2);
			linearVelocity = rig.linearVelocity;
			componentInParent.AddForceAtPosition(linearVelocity.normalized * collisionForce * num2, collision.contacts[0].point, 2f);
			componentInParent.refs.afflictions.AddThorn(collision.contacts[0].point, 0);
			if (num2 > 0.6f)
			{
				componentInParent.refs.afflictions.AddThorn(collision.contacts[0].point, 0);
			}
		}
	}

	public IEnumerator IgnoreTarget(Character target)
	{
		ignored.Add(target);
		yield return (object)new WaitForSeconds(1f);
		ignored.Remove(target);
	}
}
