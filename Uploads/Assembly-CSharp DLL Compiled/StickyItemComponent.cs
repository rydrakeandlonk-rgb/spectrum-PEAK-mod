using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class StickyItemComponent : ItemComponent
{
	public static List<StickyItemComponent> ALL_STUCK_ITEMS = new List<StickyItemComponent>();

	public Vector3 stuckLocalOffset;

	public BodypartType stuckToBodypart;

	public Quaternion stuckLocalRotationOffset;

	protected Transform stuckToTransform;

	protected bool stuck;

	public float throwChargeRequirement;

	public int addWeightToStuckPlayer;

	public int addThornsToStuckPlayer;

	public Collider physicalCollider;

	public float spherecastRadius;

	protected ItemPhysicsSyncer physicsSyncer;

	private RaycastHit sphereCastHit;

	public Character stuckToCharacter { get; protected set; }

	public override void Awake()
	{
		base.Awake();
		physicsSyncer = ((Component)this).GetComponent<ItemPhysicsSyncer>();
	}

	public override void OnPlayerEnteredRoom(Player newPlayer)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (((MonoBehaviourPun)this).photonView.IsMine && Object.op_Implicit((Object)(object)stuckToCharacter))
		{
			((MonoBehaviourPun)this).photonView.RPC("RPC_StickToCharacterRemote", newPlayer, new object[3]
			{
				((MonoBehaviourPun)stuckToCharacter).photonView.ViewID,
				(int)stuckToBodypart,
				stuckLocalOffset
			});
		}
	}

	[PunRPC]
	public void RPC_StickToCharacterRemote(int characterViewID, int bodyPartType, Vector3 offset)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		PhotonView photonView = PhotonNetwork.GetPhotonView(characterViewID);
		if (!Object.op_Implicit((Object)(object)photonView))
		{
			return;
		}
		Character component = ((Component)photonView).GetComponent<Character>();
		if (!component.IsLocal)
		{
			Bodypart bodypart = component.GetBodypart((BodypartType)bodyPartType);
			if (!((Object)(object)bodypart == (Object)null))
			{
				StickToCharacterLocal(component, bodypart, offset);
			}
		}
	}

	internal virtual void StickToCharacterLocal(Character character, Bodypart bodypart, Vector3 worldOffset)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		if (item.itemState == ItemState.Ground && !((Object)(object)character == (Object)null))
		{
			stuck = true;
			stuckToCharacter = character;
			stuckToTransform = bodypart.transform;
			item.SetKinematic(value: true);
			physicalCollider.isTrigger = true;
			item.rig.angularVelocity = Vector3.zero;
			item.rig.linearVelocity = Vector3.zero;
			Debug.Log((object)$"Stuck to {((Object)((Component)character).gameObject).name} with offset distance {worldOffset.magnitude}");
			if (bodypart.partType == BodypartType.Foot_R || bodypart.partType == BodypartType.Foot_L)
			{
				worldOffset.y = Mathf.Max(worldOffset.y, 0f);
			}
			stuckToBodypart = bodypart.partType;
			stuckLocalOffset = stuckToTransform.InverseTransformVector(worldOffset);
			stuckLocalRotationOffset = stuckToTransform.rotation * Quaternion.Inverse(((Component)this).transform.rotation);
			physicsSyncer.shouldSync = false;
			if (!ALL_STUCK_ITEMS.Contains(this))
			{
				ALL_STUCK_ITEMS.Add(this);
			}
			character.refs.afflictions.UpdateWeight();
			if (character.IsLocal)
			{
				((MonoBehaviourPun)this).photonView.RPC("RPC_StickToCharacterRemote", (RpcTarget)1, new object[3]
				{
					((MonoBehaviourPun)character).photonView.ViewID,
					(int)bodypart.partType,
					worldOffset
				});
			}
		}
	}

	private void Unstick()
	{
		Character character = stuckToCharacter;
		stuck = false;
		item.SetKinematic(value: false);
		physicalCollider.isTrigger = false;
		stuckToCharacter = null;
		stuckToTransform = null;
		ALL_STUCK_ITEMS.Remove(this);
		physicsSyncer.shouldSync = true;
		if (Object.op_Implicit((Object)(object)character))
		{
			character.refs.afflictions.UpdateWeight();
		}
	}

	private void OnDestroy()
	{
		ALL_STUCK_ITEMS.Remove(this);
		if (Object.op_Implicit((Object)(object)stuckToCharacter))
		{
			stuckToCharacter.refs.afflictions.UpdateWeight();
		}
	}

	private void Update()
	{
		if (stuck && item.itemState != ItemState.Ground)
		{
			Unstick();
		}
	}

	protected virtual void FixedUpdate()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (stuck)
		{
			item.rig.MovePosition(stuckToTransform.TransformPoint(stuckLocalOffset));
			item.rig.MoveRotation(stuckToTransform.rotation * stuckLocalRotationOffset);
		}
	}

	public override void OnInstanceDataSet()
	{
	}
}
