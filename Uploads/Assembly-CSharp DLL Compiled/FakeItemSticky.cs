using System;
using Photon.Pun;
using UnityEngine;

public class FakeItemSticky : FakeItem
{
	public bool stickOnCollision = true;

	public Collider physicalCollider;

	private bool collided;

	private void Start()
	{
		if (Application.isPlaying)
		{
			CollisionModifier component = ((Component)physicalCollider).GetComponent<CollisionModifier>();
			component.onCollide = (Action<Character, CollisionModifier, Collision, Bodypart>)Delegate.Combine(component.onCollide, new Action<Character, CollisionModifier, Collision, Bodypart>(OnCollide));
		}
	}

	private void OnCollide(Character character, CollisionModifier modifier, Collision collision, Bodypart bodyPart)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (character.IsLocal && !character.data.isInvincible && !collided)
		{
			collided = true;
			((MonoBehaviourPun)FakeItemManager.Instance).photonView.RPC("RPC_RequestStickFakeItemToPlayer", (RpcTarget)2, new object[4]
			{
				((MonoBehaviourPun)character).photonView.ViewID,
				index,
				(int)bodyPart.partType,
				((Component)this).transform.position - bodyPart.transform.position
			});
		}
	}

	public override void UnPickUpVisibly()
	{
		base.UnPickUpVisibly();
		collided = false;
	}
}
