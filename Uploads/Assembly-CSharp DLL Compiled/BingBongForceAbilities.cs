using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

[DefaultExecutionOrder(1000002)]
public class BingBongForceAbilities : MonoBehaviour
{
	private PhotonView view;

	private Transform bingbong;

	public BingBongPhysics.PhysicsType physicsType;

	public float force;

	public float drag;

	public float fallAmount;

	public float removeAfterSeconds = 2f;

	public float effectTime = 2f;

	private void Start()
	{
		view = ((Component)this).GetComponent<PhotonView>();
		if (physicsType == BingBongPhysics.PhysicsType.ForcePush_Gentle || physicsType == BingBongPhysics.PhysicsType.ForcePush)
		{
			DoEffect();
		}
	}

	private void LateUpdate()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).transform.position = bingbong.position;
		((Component)this).transform.rotation = bingbong.rotation;
	}

	private void Update()
	{
		removeAfterSeconds -= Time.deltaTime;
		effectTime -= Time.deltaTime;
		if (view.IsMine && removeAfterSeconds <= 0f)
		{
			PhotonNetwork.Destroy(((Component)this).gameObject);
		}
	}

	private void FixedUpdate()
	{
		if (effectTime > 0f && physicsType != BingBongPhysics.PhysicsType.ForcePush_Gentle && physicsType != BingBongPhysics.PhysicsType.ForcePush)
		{
			DoEffect();
		}
	}

	private void DoEffect()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		foreach (Character target in GetTargets())
		{
			target.refs.movement.ApplyExtraDrag(drag, ignoreRagdoll: true);
			target.AddForce(GetForceDirection(target.Center) * force);
			target.data.sinceGrounded = Mathf.Clamp(target.data.sinceGrounded, 0f, 0.25f);
			if (fallAmount > 0.01f && target.IsLocal)
			{
				target.Fall(fallAmount);
			}
		}
	}

	private Vector3 GetForceDirection(Vector3 playerPos)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (physicsType == BingBongPhysics.PhysicsType.Blow)
		{
			return bingbong.forward;
		}
		if (physicsType == BingBongPhysics.PhysicsType.Suck)
		{
			return -bingbong.forward;
		}
		if (physicsType == BingBongPhysics.PhysicsType.ForcePush)
		{
			return bingbong.forward;
		}
		if (physicsType == BingBongPhysics.PhysicsType.ForcePush_Gentle)
		{
			return bingbong.forward;
		}
		if (physicsType == BingBongPhysics.PhysicsType.ForceGrab)
		{
			return TargetPos() - playerPos;
		}
		return Vector3.zero;
	}

	private List<Character> GetTargets()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = TargetPos();
		float num = 5f;
		List<Character> list = new List<Character>();
		foreach (Character allCharacter in Character.AllCharacters)
		{
			if (Vector3.Distance(val, allCharacter.Center) < num)
			{
				list.Add(allCharacter);
			}
		}
		return list;
	}

	private Vector3 TargetPos()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		return ((Component)this).transform.TransformPoint(Vector3.forward * 5f);
	}
}
