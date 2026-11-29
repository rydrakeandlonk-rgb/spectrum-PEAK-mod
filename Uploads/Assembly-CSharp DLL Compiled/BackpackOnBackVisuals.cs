using Peak;
using Photon.Pun;
using UnityEngine;

public class BackpackOnBackVisuals : BackpackVisuals, IInteractibleConstant, IInteractible
{
	private static readonly int Interactable = Shader.PropertyToID("_Interactable");

	public Character character;

	public float openRadialMenuTime = 0.25f;

	private MeshRenderer[] renderers;

	private Color[] defaultTints;

	public int slotCount = 4;

	public BackpackSlot.BackpackType backpackType;

	public GameObject view;

	public RocketFX rocketFX;

	public Collider rocketColl;

	public bool holdOnFinish => false;

	public override Character GetCharacter()
	{
		return character;
	}

	protected void Awake()
	{
		character = ((Component)this).GetComponentInParent<Character>();
		InitRenderers();
	}

	public void SetViewActive(bool active)
	{
		if (view.activeSelf != active)
		{
			view.SetActive(active);
			if (active)
			{
				RefreshCooking();
			}
		}
	}

	private void InitRenderers()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		renderers = ((Component)this).GetComponentsInChildren<MeshRenderer>();
		defaultTints = new Color[renderers.Length];
		for (int i = 0; i < renderers.Length; i++)
		{
			defaultTints[i] = ((Renderer)renderers[i]).material.GetColor("_Tint");
		}
	}

	private void RefreshCooking()
	{
		if (character.player.backpackSlot.data.TryGetDataEntry<IntItemData>(DataEntryKey.CookedAmount, out var value))
		{
			CookVisually(value.Value);
		}
	}

	protected virtual void CookVisually(int cookedAmount)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (renderers == null)
		{
			InitRenderers();
		}
		for (int i = 0; i < renderers.Length; i++)
		{
			if (cookedAmount > 0)
			{
				((Renderer)renderers[i]).material.SetColor("_Tint", defaultTints[i] * ItemCooking.GetCookColor(cookedAmount));
			}
		}
	}

	public override BackpackData GetBackpackData()
	{
		if (!character.player.backpackSlot.data.TryGetDataEntry<BackpackData>(DataEntryKey.BackpackData, out var value))
		{
			character.player.backpackSlot.data.RegisterNewEntry<BackpackData>(DataEntryKey.BackpackData);
		}
		return value;
	}

	protected override void PutItemInBackpack(GameObject visual, byte slotID)
	{
		visual.GetComponent<PhotonView>().RPC("PutInBackpackRPC", (RpcTarget)0, new object[2]
		{
			slotID,
			BackpackReference.GetFromEquippedBackpack(character)
		});
	}

	public bool IsInteractible(Character interactor)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = HelperFunctions.ZeroY(interactor.data.lookDirection);
		Vector3 val2 = HelperFunctions.ZeroY(((Component)this).transform.forward);
		return Vector3.Angle(val, val2) < 110f;
	}

	public void Interact(Character interactor)
	{
	}

	public void HoverEnter()
	{
		MeshRenderer componentInChildren = ((Component)this).GetComponentInChildren<MeshRenderer>();
		if (Object.op_Implicit((Object)(object)componentInChildren))
		{
			((Renderer)componentInChildren).material.SetFloat(Interactable, 1f);
		}
	}

	public void HoverExit()
	{
		MeshRenderer componentInChildren = ((Component)this).GetComponentInChildren<MeshRenderer>();
		if (Object.op_Implicit((Object)(object)componentInChildren))
		{
			((Renderer)componentInChildren).material.SetFloat(Interactable, 0f);
		}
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
		if (backpackType == BackpackSlot.BackpackType.Rocketpack)
		{
			return LocalizedText.GetText("light");
		}
		return LocalizedText.GetText("open");
	}

	public string GetName()
	{
		return LocalizedText.GetText("SOMEONESPACK").Replace("@", LocalizedText.GetText("NAME_" + backpackType.ToString().ToUpper())).Replace("#", character.characterName);
	}

	public bool IsConstantlyInteractable(Character interactor)
	{
		return IsInteractible(interactor);
	}

	public float GetInteractTime(Character interactor)
	{
		return openRadialMenuTime;
	}

	public void Interact_CastFinished(Character interactor)
	{
		if (backpackType == BackpackSlot.BackpackType.Rocketpack)
		{
			character.refs.backpackHandler.LightRocket(3f);
		}
		else
		{
			GUIManager.instance.OpenBackpackWheel(BackpackReference.GetFromEquippedBackpack(character), slotCount, backpackType);
		}
	}

	public void CancelCast(Character interactor)
	{
	}

	public void ReleaseInteract(Character interactor)
	{
	}
}
