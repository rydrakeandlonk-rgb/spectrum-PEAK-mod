using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;
using Zorro.Core;

public class CharacterCarrying : MonoBehaviour
{
	private Character character;

	private void Start()
	{
		character = ((Component)this).GetComponent<Character>();
	}

	private void FixedUpdate()
	{
		if (character.data.isCarried && (Object)(object)character.data.carrier == (Object)null)
		{
			CarrierGone();
		}
		if (Object.op_Implicit((Object)(object)character.data.carrier))
		{
			GetCarried();
		}
	}

	private void Update()
	{
		if (Object.op_Implicit((Object)(object)character.data.carriedPlayer) && (character.data.carriedPlayer.data.dead || !character.data.carriedPlayer.data.fullyPassedOut || character.data.fullyPassedOut || character.data.dead) && character.refs.view.IsMine)
		{
			Drop(character.data.carriedPlayer);
		}
	}

	private void ToggleCarryPhysics(bool setCarried)
	{
		character.refs.ragdoll.ToggleCollision(!setCarried);
		character.refs.animations.SetBool("IsCarried", setCarried);
	}

	private void GetCarried()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = Vector3.ClampMagnitude(character.data.carrier.refs.carryPosRef.position + character.data.carrier.data.avarageVelocity * 0.06f - character.Center, 1f);
		character.AddForce(val * 500f);
		character.refs.movement.ApplyExtraDrag(0.5f, ignoreRagdoll: true);
		character.data.sinceGrounded = 0f;
	}

	internal void StartCarry(Character target)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		character.refs.items.EquipSlot(Optionable<byte>.None);
		((MonoBehaviourPun)character).photonView.RPC("RPCA_StartCarry", (RpcTarget)0, new object[1] { ((MonoBehaviourPun)target).photonView });
	}

	[PunRPC]
	public void RPCA_StartCarry(PhotonView targetView)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		Character component = ((Component)targetView).GetComponent<Character>();
		BackpackSlot backpackSlot = character.player.backpackSlot;
		if (!backpackSlot.IsEmpty())
		{
			if (PhotonNetwork.IsMasterClient)
			{
				PhotonNetwork.InstantiateItemRoom(backpackSlot.GetPrefabName(), component.GetBodypart(BodypartType.Torso).transform.position, Quaternion.identity, true).GetComponent<PhotonView>().RPC("SetItemInstanceDataRPC", (RpcTarget)0, new object[1] { backpackSlot.data });
			}
			backpackSlot.EmptyOut();
		}
		else if ((Object)(object)character.data.carriedPlayer != (Object)null)
		{
			character.refs.carriying.Drop(character.data.carriedPlayer);
			return;
		}
		component.refs.carriying.ToggleCarryPhysics(setCarried: true);
		component.data.isCarried = true;
		character.data.carriedPlayer = component;
		component.data.carrier = character;
		component.refs.afflictions.SubtractStatus(CharacterAfflictions.STATUSTYPE.FlyTrap, 1f, fromRPC: true);
		component.refs.afflictions.SubtractStatus(CharacterAfflictions.STATUSTYPE.Web, 1f, fromRPC: true);
		List<Character> allPlayerCharacters = PlayerHandler.GetAllPlayerCharacters();
		for (int i = 0; i < allPlayerCharacters.Count; i++)
		{
			allPlayerCharacters[i].refs.afflictions.UpdateWeight();
		}
	}

	internal void Drop(Character target)
	{
		((MonoBehaviourPun)character).photonView.RPC("RPCA_Drop", (RpcTarget)0, new object[1] { ((MonoBehaviourPun)target).photonView });
	}

	[PunRPC]
	public void RPCA_Drop(PhotonView targetView)
	{
		Character component = ((Component)targetView).GetComponent<Character>();
		component.refs.carriying.ToggleCarryPhysics(setCarried: false);
		component.data.isCarried = false;
		component.data.carrier = null;
		character.data.carriedPlayer = null;
		List<Character> allPlayerCharacters = PlayerHandler.GetAllPlayerCharacters();
		for (int i = 0; i < allPlayerCharacters.Count; i++)
		{
			allPlayerCharacters[i].refs.afflictions.UpdateWeight();
		}
	}

	private void CarrierGone()
	{
		character.refs.carriying.ToggleCarryPhysics(setCarried: false);
	}
}
