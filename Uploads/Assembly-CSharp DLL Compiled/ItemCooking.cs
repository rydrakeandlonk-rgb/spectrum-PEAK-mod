using System.Linq;
using Photon.Pun;
using UnityEngine;
using UnityEngine.Serialization;
using Zorro.Core;

public class ItemCooking : ItemComponent
{
	private enum NetworkedCooking
	{
		StartSmoking,
		StopSmoking,
		FinishCooking,
		Explode
	}

	public int preCooked;

	[SerializeField]
	protected bool disableCooking;

	[FormerlySerializedAs("burnInstantly")]
	public bool wreckWhenCooked;

	public bool ignoreDefaultCookBehavior;

	public bool ignoreDefaultPoisonBehavior;

	[SerializeReference]
	public AdditionalCookingBehavior[] additionalCookingBehaviors = new AdditionalCookingBehavior[0];

	private Renderer[] renderers;

	private Color[] defaultTints;

	private bool setup;

	public static Color DefaultCookColorMultiplier = new Color(0.66f, 0.47f, 0.25f);

	public static Color BurntCookColorMultiplier = new Color(0.05f, 0.05f, 0.1f);

	public const int COOKING_MAX = 12;

	public GameObject explosionPrefab;

	public int timesCookedLocal { get; protected set; }

	public bool canBeCooked => !disableCooking;

	private bool hasExplosion
	{
		get
		{
			AdditionalCookingBehavior[] array = additionalCookingBehaviors;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] is CookingBehavior_Explode)
				{
					return true;
				}
			}
			return false;
		}
	}

	public override void OnInstanceDataSet()
	{
		UpdateCookedBehavior();
	}

	public virtual void UpdateCookedBehavior()
	{
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		if (setup)
		{
			item.WasActive();
		}
		IntItemData data = item.GetData<IntItemData>(DataEntryKey.CookedAmount);
		if (data.Value == 0)
		{
			data.Value += preCooked;
		}
		if (!setup)
		{
			setup = true;
			Renderer[] componentsInChildren = (Renderer[])(object)((Component)this).GetComponentsInChildren<MeshRenderer>();
			renderers = componentsInChildren;
			componentsInChildren = (Renderer[])(object)((Component)this).GetComponentsInChildren<SkinnedMeshRenderer>(true);
			Renderer[] array = componentsInChildren;
			if (array.Length != 0)
			{
				renderers = renderers.Concat(array).ToArray();
			}
			defaultTints = new Color[renderers.Length];
			for (int i = 0; i < renderers.Length; i++)
			{
				defaultTints[i] = renderers[i].material.GetColor("_Tint");
			}
		}
		int num = data.Value - timesCookedLocal;
		CookVisually(data.Value);
		if (!ignoreDefaultCookBehavior && num > 0)
		{
			for (int j = 1 + timesCookedLocal; j <= data.Value; j++)
			{
				ChangeStatsCooked(j);
			}
		}
		RunAdditionalCookingBehaviors(data.Value);
		timesCookedLocal = data.Value;
	}

	protected void RunAdditionalCookingBehaviors(int cookedAmount)
	{
		AdditionalCookingBehavior[] array = additionalCookingBehaviors;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Cook(this, cookedAmount);
		}
	}

	protected virtual void CookVisually(int cookedAmount)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (cookedAmount <= 0)
		{
			return;
		}
		for (int i = 0; i < renderers.Length; i++)
		{
			for (int j = 0; j < renderers[i].materials.Length; j++)
			{
				renderers[i].materials[j].SetColor("_Tint", defaultTints[i] * GetCookColor(cookedAmount));
			}
		}
	}

	public static Color GetCookColor(int cookAmount)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		Color result = Color.white;
		if (cookAmount == 1)
		{
			result = DefaultCookColorMultiplier;
		}
		else if (cookAmount == 2)
		{
			result = DefaultCookColorMultiplier * 0.5f;
		}
		else if (cookAmount > 2)
		{
			result = BurntCookColorMultiplier;
		}
		result.a = 1f;
		return result;
	}

	[PunRPC]
	private void SyncCookingStateRPC(NetworkedCooking newState)
	{
		switch (newState)
		{
		case NetworkedCooking.StartSmoking:
			item.particles.EnableSmoke(active: true);
			break;
		case NetworkedCooking.StopSmoking:
			item.particles.EnableSmoke(active: false);
			break;
		case NetworkedCooking.FinishCooking:
			FinishCookingImpl();
			break;
		case NetworkedCooking.Explode:
			CookingExplodeImpl();
			break;
		}
	}

	private void FinishCookingImpl()
	{
		item.particles.EnableSmoke(active: false);
		IntItemData data = GetData<IntItemData>(DataEntryKey.CookedAmount);
		if (wreckWhenCooked)
		{
			data.Value = 5;
		}
		else if (data.Value < 12)
		{
			data.Value++;
		}
		UpdateCookedBehavior();
	}

	public void StartCookingVisuals()
	{
		((MonoBehaviourPun)this).photonView.RPC("SyncCookingStateRPC", (RpcTarget)0, new object[1] { NetworkedCooking.StartSmoking });
	}

	public void Wreck()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		ItemComponent[] components = ((Component)this).GetComponents<ItemComponent>();
		for (int num = components.Length - 1; num >= 0; num--)
		{
			if ((Object)(object)components[num] != (Object)(object)this)
			{
				Object.Destroy((Object)(object)components[num]);
			}
		}
		ItemAction[] components2 = ((Component)this).GetComponents<ItemAction>();
		for (int num2 = components2.Length - 1; num2 >= 0; num2--)
		{
			Object.Destroy((Object)(object)components2[num2]);
		}
		item.overrideUsability = Optionable<bool>.Some(false);
	}

	private void ChangeStatsCooked(int totalCooked)
	{
		if (wreckWhenCooked && totalCooked > 0)
		{
			Wreck();
			return;
		}
		Action_RestoreHunger component = ((Component)this).GetComponent<Action_RestoreHunger>();
		if (Object.op_Implicit((Object)(object)component))
		{
			if (totalCooked < 2)
			{
				component.restorationAmount *= 2f;
			}
			else if (totalCooked > 2)
			{
				component.restorationAmount = Mathf.Max(component.restorationAmount - 0.05f, 0f);
			}
		}
		Action_GiveExtraStamina action_GiveExtraStamina = ((Component)this).GetComponent<Action_GiveExtraStamina>();
		if (!Object.op_Implicit((Object)(object)action_GiveExtraStamina))
		{
			action_GiveExtraStamina = ((Component)this).gameObject.AddComponent<Action_GiveExtraStamina>();
			action_GiveExtraStamina.OnConsumed = true;
		}
		if (totalCooked < 2)
		{
			action_GiveExtraStamina.amount = Mathf.Max(0.1f, action_GiveExtraStamina.amount * 1.5f);
		}
		else if (totalCooked > 2)
		{
			action_GiveExtraStamina.amount = 0f;
		}
		if (totalCooked >= 4 && !ignoreDefaultPoisonBehavior)
		{
			Action_ModifyStatus action_ModifyStatus = ((Component)this).GetComponents<Action_ModifyStatus>().FirstOrDefault((Action_ModifyStatus a) => a.statusType == CharacterAfflictions.STATUSTYPE.Poison);
			if (!Object.op_Implicit((Object)(object)action_ModifyStatus))
			{
				action_ModifyStatus = ((Component)this).gameObject.AddComponent<Action_ModifyStatus>();
				action_ModifyStatus.OnConsumed = true;
				action_ModifyStatus.statusType = CharacterAfflictions.STATUSTYPE.Poison;
			}
			action_ModifyStatus.changeAmount += 0.1f;
		}
	}

	public void CancelCookingVisuals()
	{
		((MonoBehaviourPun)this).photonView.RPC("SyncCookingStateRPC", (RpcTarget)0, new object[1] { NetworkedCooking.StopSmoking });
	}

	public void FinishCooking()
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		if (!((MonoBehaviourPun)this).photonView.AmController)
		{
			return;
		}
		((MonoBehaviourPun)this).photonView.RPC("SyncCookingStateRPC", (RpcTarget)0, new object[1] { NetworkedCooking.FinishCooking });
		if (Object.op_Implicit((Object)(object)item.holderCharacter))
		{
			item.holderCharacter.player.itemsChangedAction?.Invoke(item.holderCharacter.player.itemSlots);
			if (item.holderCharacter.refs.items?.cookSfx != null)
			{
				item.holderCharacter.refs.items.cookSfx.Play(((Component)this).transform.position);
			}
		}
	}

	public void Explode()
	{
		if (((MonoBehaviourPun)this).photonView.IsMine)
		{
			((MonoBehaviourPun)this).photonView.RPC("SyncCookingStateRPC", (RpcTarget)0, new object[1] { NetworkedCooking.Explode });
		}
	}

	private void CookingExplodeImpl()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)explosionPrefab))
		{
			Object.Instantiate<GameObject>(explosionPrefab, ((Component)this).transform.position, ((Component)this).transform.rotation);
		}
		if ((Object)(object)Character.localCharacter.data.currentItem == (Object)(object)item)
		{
			Player.localPlayer.EmptySlot(Character.localCharacter.refs.items.currentSelectedSlot);
			Character.localCharacter.refs.afflictions.UpdateWeight();
		}
		item.ClearDataFromBackpack();
		if (((MonoBehaviourPun)this).photonView.IsMine)
		{
			PhotonNetwork.Destroy(((Component)this).gameObject);
		}
	}

	static ItemCooking()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
	}
}
