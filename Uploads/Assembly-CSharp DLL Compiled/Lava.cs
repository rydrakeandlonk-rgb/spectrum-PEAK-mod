using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;
using Zorro.Core;

public class Lava : MonoBehaviour
{
	private List<Character> hitPlayers = new List<Character>();

	public float heatRate = 0.5f;

	public float heat = 0.02f;

	public float height = 10f;

	public bool isKiln;

	private Bounds bounds;

	private float counter;

	public Dictionary<Item, float> itemToCookTime = new Dictionary<Item, float>();

	private List<Item> itemToRemoveList = new List<Item>();

	private List<Item> itemToCookList = new List<Item>();

	private void Start()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		MeshRenderer componentInChildren = ((Component)this).GetComponentInChildren<MeshRenderer>();
		bounds = (Object.op_Implicit((Object)(object)componentInChildren) ? ((Renderer)componentInChildren).bounds : default(Bounds));
	}

	private void Update()
	{
		if (Object.op_Implicit((Object)(object)Character.localCharacter))
		{
			Heat();
			TryCookItems();
		}
	}

	private void FixedUpdate()
	{
		if (!((Object)(object)Character.localCharacter == (Object)null))
		{
			DoEffects();
		}
	}

	private void Heat()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		Character localCharacter = Character.localCharacter;
		counter += Time.deltaTime;
		if (!OutsideBounds(localCharacter.Center))
		{
			float num = localCharacter.Center.y - ((Component)this).transform.position.y;
			float num2 = 1f - Mathf.Clamp01(num / height);
			if (!(num2 < 0.01f) && !(counter < heatRate))
			{
				counter = 0f;
				localCharacter.refs.afflictions.AddStatus(CharacterAfflictions.STATUSTYPE.Hot, num2 * heat * 1.5f);
			}
		}
	}

	protected virtual bool OutsideBounds(Vector3 pos)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (pos.x > bounds.max.x)
		{
			return true;
		}
		if (pos.x < bounds.min.x)
		{
			return true;
		}
		if (pos.z > bounds.max.z)
		{
			return true;
		}
		if (pos.z < bounds.min.z)
		{
			return true;
		}
		return false;
	}

	private void DoEffects()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		Character localCharacter = Character.localCharacter;
		if (!OutsideBounds(localCharacter.Center) && !(localCharacter.Center.y - 0.5f > ((Component)this).transform.position.y))
		{
			localCharacter.AddForce(Vector3.up * 80f, 0.5f);
			localCharacter.data.sinceGrounded = 0f;
			localCharacter.refs.movement.ApplyExtraDrag(0.8f, ignoreRagdoll: true);
			if (!hitPlayers.Contains(localCharacter) && !localCharacter.data.dead && !(localCharacter.refs.afflictions.statusSum > 1.9f))
			{
				HitPlayer(localCharacter);
				((MonoBehaviour)this).StartCoroutine(IHoldPlayer(localCharacter));
			}
		}
	}

	private void HitPlayer(Character item)
	{
		item.refs.afflictions.AddStatus(CharacterAfflictions.STATUSTYPE.Injury, 0.25f);
		item.refs.afflictions.AddStatus(CharacterAfflictions.STATUSTYPE.Hot, 0.25f);
		item.data.sinceGrounded = 0f;
	}

	private IEnumerator IHoldPlayer(Character item)
	{
		hitPlayers.Add(item);
		yield return (object)new WaitForSeconds(1f);
		hitPlayers.Remove(item);
	}

	private void TryCookItems()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		if (!PhotonNetwork.IsMasterClient)
		{
			return;
		}
		for (int i = 0; i < Item.ALL_ACTIVE_ITEMS.Count; i++)
		{
			Item item = Item.ALL_ACTIVE_ITEMS[i];
			if (ClassExtensionsMethods.UnityObjectExists<Item>(item) && item.itemState != ItemState.Held && !OutsideBounds(item.Center()))
			{
				if ((item.itemState == ItemState.InBackpack && item.backpackReference.IsSome && item.backpackReference.Value.Item2.type == BackpackReference.BackpackType.Equipped) || TestSacrificeIdol(item))
				{
					return;
				}
				if (item.cooking.canBeCooked && item.cooking.timesCookedLocal < 12 && GetItemCookAmount(item) > 0f && itemToCookTime.TryAdd(item, 0f))
				{
					((Component)item).GetComponent<ItemCooking>().StartCookingVisuals();
				}
			}
		}
		itemToRemoveList.Clear();
		itemToCookList.Clear();
		foreach (Item key in itemToCookTime.Keys)
		{
			if ((Object)(object)key == (Object)null)
			{
				itemToRemoveList.Add(key);
			}
			else if (OutsideBounds(key.Center()) || key.cooking.timesCookedLocal >= 12)
			{
				itemToRemoveList.Add(key);
				((Component)key).GetComponent<ItemCooking>().CancelCookingVisuals();
			}
			else
			{
				itemToCookList.Add(key);
			}
		}
		foreach (Item itemToCook in itemToCookList)
		{
			itemToCook.WasActive();
			float num = GetItemCookAmount(itemToCook) * Time.deltaTime;
			itemToCookTime[itemToCook] += num;
			if (itemToCookTime[itemToCook] >= 1f)
			{
				((Component)itemToCook).GetComponent<ItemCooking>().FinishCooking();
				itemToCookTime[itemToCook] = 0f;
			}
		}
		foreach (Item itemToRemove in itemToRemoveList)
		{
			itemToCookTime.Remove(itemToRemove);
		}
	}

	private float GetItemCookAmount(Item item)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		float num = item.Center().y - ((Component)this).transform.position.y;
		float num2 = 1f - Mathf.Clamp01(num / height);
		if (num2 < 0.01f)
		{
			return 0f;
		}
		return num2 * 0.7f;
	}

	protected virtual bool ValidIdolSacrifice(Item item)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (!isKiln || !((MonoBehaviourPun)item).photonView.IsMine || item.Center().y > ((Component)this).transform.position.y || !item.itemTags.HasFlag(Item.ItemTags.GoldenIdol))
		{
			return false;
		}
		return true;
	}

	private bool TestSacrificeIdol(Item item)
	{
		if (!ValidIdolSacrifice(item))
		{
			return false;
		}
		PhotonNetwork.Destroy(((Component)item).gameObject);
		GameUtils.instance.ThrowSacrificeAchievement();
		return true;
	}
}
