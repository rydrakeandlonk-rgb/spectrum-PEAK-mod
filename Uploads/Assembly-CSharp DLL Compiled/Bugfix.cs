using System;
using System.Collections.Generic;
using Peak.Afflictions;
using Photon.Pun;
using Unity.Collections;
using UnityEngine;

public class Bugfix : MonoBehaviour, IInteractible, IPunObservable
{
	public Item bugItem;

	private Transform leg;

	private Vector3 localPos;

	private Vector3 forward;

	private Vector3 up;

	public float maxStatus = 0.5f;

	private float totalStatusApplied;

	private float lifeTime;

	private PhotonView photonView;

	[SerializeField]
	[ReadOnly]
	private Character targetCharacter;

	public static Dictionary<Bugfix, Character> AllAttachedBugs = new Dictionary<Bugfix, Character>();

	private float counter;

	[SerializeField]
	[ReadOnly]
	private int targetCharacterID = -1;

	private float destroyCountdown = 5f;

	private void Start()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).transform.localScale = Vector3.zero;
		photonView = ((Component)this).GetComponent<PhotonView>();
	}

	private void LateUpdate()
	{
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		counter += Time.deltaTime;
		lifeTime += Time.deltaTime;
		if (!Object.op_Implicit((Object)(object)targetCharacter) && targetCharacterID != -1)
		{
			TryFindCharacterAndAttachBug(targetCharacterID);
		}
		if (Object.op_Implicit((Object)(object)targetCharacter))
		{
			if (!targetCharacter.data.dead)
			{
				if (targetCharacter.IsLocal && counter > 29f)
				{
					targetCharacter.refs.afflictions.AddAffliction(new Affliction_PreventPoisonHealing(30f));
					if (totalStatusApplied < maxStatus || targetCharacter.refs.afflictions.GetCurrentStatus(CharacterAfflictions.STATUSTYPE.Poison) < 0.5f)
					{
						targetCharacter.refs.afflictions.AddStatus(CharacterAfflictions.STATUSTYPE.Poison, 0.05f);
						totalStatusApplied += 0.05f;
					}
					counter = 0f;
				}
				Vector3 position = leg.TransformPoint(localPos);
				((Component)this).transform.position = position;
				Quaternion rotation = Quaternion.LookRotation(leg.TransformDirection(forward), leg.TransformDirection(up));
				((Component)this).transform.rotation = rotation;
				((Component)this).transform.localScale = Vector3.LerpUnclamped(Vector3.zero, Vector3.one, lifeTime / 300f);
			}
			else if (photonView.IsMine)
			{
				PhotonNetwork.Destroy(((Component)this).gameObject);
			}
		}
		else if (photonView.IsMine)
		{
			destroyCountdown -= Time.deltaTime;
			if (destroyCountdown <= 0f)
			{
				PhotonNetwork.Destroy(((Component)this).gameObject);
			}
		}
	}

	public void AttachBug(int targetID)
	{
		targetCharacterID = targetID;
	}

	public void TryFindCharacterAndAttachBug(int targetID)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		if (!AllAttachedBugs.ContainsKey(this))
		{
			PhotonView val = PhotonView.Find(targetID);
			if (Object.op_Implicit((Object)(object)val))
			{
				targetCharacter = ((Component)val).GetComponent<Character>();
				Rigidbody bodypartRig = targetCharacter.GetBodypartRig(BodypartType.Knee_R);
				leg = ((Component)bodypartRig).transform;
				localPos = new Vector3(-0.27054f, 0f, -0.17134f);
				Vector3 position = ((Component)bodypartRig).transform.TransformPoint(localPos);
				Vector3 val2 = new Vector3(0f, 55f, 0f);
				Quaternion rotation = ((Component)bodypartRig).transform.rotation * Quaternion.Euler(val2);
				((Component)this).transform.position = position;
				((Component)this).transform.rotation = rotation;
				forward = leg.InverseTransformDirection(((Component)this).transform.forward);
				up = leg.InverseTransformDirection(((Component)this).transform.up);
				AllAttachedBugs.Add(this, targetCharacter);
			}
		}
	}

	private void OnDestroy()
	{
		AllAttachedBugs.Remove(this);
	}

	public bool IsInteractible(Character interactor)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		float num = Vector3.Angle(((Component)this).transform.position - ((Component)MainCamera.instance).transform.position, ((Component)MainCamera.instance).transform.forward);
		float num2 = ((Character.AllCharacters.Count == 1) ? 15f : 0f);
		if (num > 2f + num2 + lifeTime / 60f)
		{
			return false;
		}
		return true;
	}

	public void Interact(Character interactor)
	{
		GameUtils.instance.InstantiateAndGrab(bugItem, interactor);
		photonView.RPC("RPCA_Remove", (RpcTarget)0, Array.Empty<object>());
	}

	[PunRPC]
	public void RPCA_Remove()
	{
		if (photonView.IsMine)
		{
			PhotonNetwork.Destroy(((Component)this).gameObject);
		}
	}

	public void HoverEnter()
	{
	}

	public void HoverExit()
	{
	}

	public Vector3 Center()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ((Component)this).transform.position;
	}

	public Transform GetTransform()
	{
		return ((Component)this).transform;
	}

	public string GetInteractionText()
	{
		return LocalizedText.GetText("TICKINTERACT");
	}

	public string GetName()
	{
		return LocalizedText.GetText("TICK");
	}

	public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
		if (stream.IsWriting)
		{
			stream.SendNext((object)targetCharacterID);
		}
		else
		{
			targetCharacterID = (int)stream.ReceiveNext();
		}
	}
}
