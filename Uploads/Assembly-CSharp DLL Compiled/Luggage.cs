using System;
using System.Collections;
using System.Collections.Generic;
using Peak.Network;
using Photon.Pun;
using UnityEngine;
using Zorro.Core;

public class Luggage : Spawner, IInteractibleConstant, IInteractible
{
	public enum LuggageState
	{
		Closed,
		Open
	}

	public string displayName;

	private Animator anim;

	[SerializeField]
	protected LuggageState state;

	private PhotonView photonView;

	public float timeToOpen;

	private MaterialPropertyBlock mpb;

	public static List<Luggage> ALL_LUGGAGE = new List<Luggage>();

	public GameObject activateOnOpen;

	private Renderer[] _mr;

	public bool IsOpen => state == LuggageState.Open;

	private Renderer[] meshRenderers
	{
		get
		{
			if (_mr == null)
			{
				_mr = ((Component)this).GetComponentsInChildren<Renderer>();
			}
			return _mr;
		}
		set
		{
			_mr = value;
		}
	}

	public bool holdOnFinish => false;

	private void Awake()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		photonView = ((Component)this).GetComponent<PhotonView>();
		anim = ((Component)this).GetComponent<Animator>();
		mpb = new MaterialPropertyBlock();
		PlayerHandler.CharacterRegistered = (Action<Character>)Delegate.Combine(PlayerHandler.CharacterRegistered, new Action<Character>(OnCharacterRegistered));
		ALL_LUGGAGE.Add(this);
	}

	public virtual void Interact(Character interactor)
	{
		anim.Play("Luggage_Unclasp");
	}

	[PunRPC]
	protected void OpenLuggageRPC(bool spawnItems)
	{
		if (state != LuggageState.Open)
		{
			if (spawnItems)
			{
				anim.Play("Luggage_Open");
			}
			state = LuggageState.Open;
			if (spawnItems)
			{
				((MonoBehaviour)this).StartCoroutine(SpawnItemRoutine());
			}
			else
			{
				((MonoBehaviour)this).StartCoroutine(OpenLaterRoutine());
			}
		}
		IEnumerator OpenLaterRoutine()
		{
			ALL_LUGGAGE.Remove(this);
			yield return (object)new WaitForSeconds(timeToOpen);
			anim.Play("Luggage_Open");
		}
		IEnumerator SpawnItemRoutine()
		{
			if (!NetCode.Session.IsHost)
			{
				yield return (object)new WaitForSeconds(0.1f);
				if ((Object)(object)activateOnOpen != (Object)null)
				{
					activateOnOpen.SetActive(true);
				}
			}
			else
			{
				while (!ALL_LUGGAGE.Contains(this))
				{
					yield return null;
				}
				ALL_LUGGAGE.Remove(this);
				yield return (object)new WaitForSeconds(0.1f);
				bool flag = this.HasSpawnTracking(out var tracker);
				if (flag && tracker.HasSpawnHistory)
				{
					foreach (PhotonView item in tracker.SpawnAndTrackFromItemHistory())
					{
						InitializePhysics(((Component)item).GetComponent<Item>());
					}
				}
				else
				{
					List<PhotonView> spawnedItems = SpawnItems(GetSpawnSpots());
					if (flag)
					{
						tracker.TrackSpawnedItems(spawnedItems);
					}
				}
				if ((Object)(object)activateOnOpen != (Object)null)
				{
					activateOnOpen.SetActive(true);
				}
			}
		}
	}

	private void OnDestroy()
	{
		PlayerHandler.CharacterRegistered = (Action<Character>)Delegate.Remove(PlayerHandler.CharacterRegistered, new Action<Character>(OnCharacterRegistered));
		if (ALL_LUGGAGE.Contains(this))
		{
			ALL_LUGGAGE.Remove(this);
		}
	}

	public Vector3 Center()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		Bounds totalBounds = HelperFunctions.GetTotalBounds((IEnumerable<Renderer>)meshRenderers);
		return totalBounds.center;
	}

	public Transform GetTransform()
	{
		return ((Component)this).transform;
	}

	public virtual string GetInteractionText()
	{
		return LocalizedText.GetText("OPEN");
	}

	public string GetName()
	{
		return LocalizedText.GetText(displayName);
	}

	public bool IsInteractible(Character interactor)
	{
		return state == LuggageState.Closed;
	}

	public void HoverEnter()
	{
		if (mpb == null)
		{
			return;
		}
		mpb.SetFloat(Item.PROPERTY_INTERACTABLE, 1f);
		for (int i = 0; i < meshRenderers.Length; i++)
		{
			if ((Object)(object)meshRenderers[i] != (Object)null)
			{
				meshRenderers[i].SetPropertyBlock(mpb);
			}
		}
	}

	public void HoverExit()
	{
		if (mpb == null)
		{
			return;
		}
		mpb.SetFloat(Item.PROPERTY_INTERACTABLE, 0f);
		for (int i = 0; i < meshRenderers.Length; i++)
		{
			if ((Object)(object)meshRenderers[i] != (Object)null)
			{
				meshRenderers[i].SetPropertyBlock(mpb);
			}
		}
	}

	public void ReleaseInteract(Character interactor)
	{
	}

	public bool IsConstantlyInteractable(Character interactor)
	{
		return state == LuggageState.Closed;
	}

	public float GetInteractTime(Character interactor)
	{
		return timeToOpen;
	}

	public void OnCharacterRegistered(Character newCharacter)
	{
		if (photonView.IsMine && state == LuggageState.Open && ((Component)this).gameObject.activeInHierarchy)
		{
			photonView.RPC("OpenLuggageRPC", ((MonoBehaviourPun)newCharacter).photonView.Owner, new object[1] { false });
		}
	}

	public void OpenImmediatelyNoNotify()
	{
		if (state != LuggageState.Open)
		{
			((MonoBehaviour)this).StartCoroutine(WaitForRoomAndOpen());
		}
		IEnumerator WaitForRoomAndOpen()
		{
			while (!PhotonNetwork.InRoom)
			{
				yield return null;
			}
			photonView.RPC("OpenLuggageRPC", (RpcTarget)0, new object[1] { true });
		}
	}

	public virtual void Interact_CastFinished(Character interactor)
	{
		if (state == LuggageState.Closed)
		{
			photonView.RPC("OpenLuggageRPC", (RpcTarget)0, new object[1] { true });
			GlobalEvents.TriggerLuggageOpened(this, interactor);
			if (((Component)this).gameObject.CompareTag("Trap") && interactor.IsLocal)
			{
				Singleton<AchievementManager>.Instance.LocalCharacterHitByTrap();
			}
		}
	}

	public void CancelCast(Character interactor)
	{
		anim.SetTrigger("Reclasp");
	}

	protected override void OffsetSpawn(Item item)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (item.offsetLuggageSpawn && !(this is RespawnChest))
		{
			Transform transform = item.transform;
			transform.position += ((Component)this).transform.rotation * item.offsetLuggagePosition;
			Transform transform2 = item.transform;
			transform2.rotation *= Quaternion.Euler(item.offsetLuggageRotation);
		}
	}
}
