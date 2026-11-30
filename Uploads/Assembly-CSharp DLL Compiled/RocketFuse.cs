using UnityEngine;

public class RocketFuse : MonoBehaviour, IInteractibleConstant, IInteractible
{
	public Rocketpack rocketPack;

	public BackpackOnBackVisuals rocketPackOnBack;

	private MaterialPropertyBlock mpb;

	private MeshRenderer[] _mr;

	public bool holdOnFinish => false;

	private MeshRenderer[] meshRenderers
	{
		get
		{
			if (_mr == null)
			{
				_mr = ((Component)this).GetComponentsInChildren<MeshRenderer>();
			}
			return _mr;
		}
		set
		{
			_mr = value;
		}
	}

	private void Awake()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		mpb = new MaterialPropertyBlock();
	}

	public void CancelCast(Character interactor)
	{
	}

	public Vector3 Center()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ((Component)this).transform.position;
	}

	public string GetInteractionText()
	{
		return LocalizedText.GetText("LIGHT");
	}

	public float GetInteractTime(Character interactor)
	{
		return 1f;
	}

	public string GetName()
	{
		return LocalizedText.GetText("SCOUTCANNONFUSE");
	}

	public Transform GetTransform()
	{
		return ((Component)this).transform;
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
				((Renderer)meshRenderers[i]).SetPropertyBlock(mpb);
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
				((Renderer)meshRenderers[i]).SetPropertyBlock(mpb);
			}
		}
	}

	public void Interact(Character interactor)
	{
	}

	public void Interact_CastFinished(Character interactor)
	{
		if (Object.op_Implicit((Object)(object)rocketPack))
		{
			rocketPack.Light();
		}
		else if (Object.op_Implicit((Object)(object)rocketPackOnBack))
		{
			rocketPackOnBack.character.refs.backpackHandler.LightRocket(3f);
		}
	}

	public bool IsConstantlyInteractable(Character interactor)
	{
		if (Object.op_Implicit((Object)(object)rocketPack))
		{
			if (!rocketPack.lit)
			{
				return rocketPack.backpack.itemState != ItemState.Held;
			}
			return false;
		}
		if (Object.op_Implicit((Object)(object)rocketPackOnBack))
		{
			if (!rocketPackOnBack.character.refs.movement.rocketLit)
			{
				return !rocketPackOnBack.character.refs.movement.rocketActive;
			}
			return false;
		}
		return false;
	}

	public bool IsInteractible(Character interactor)
	{
		if (Object.op_Implicit((Object)(object)rocketPack))
		{
			return rocketPack.backpack.itemState != ItemState.Held;
		}
		if (Object.op_Implicit((Object)(object)rocketPackOnBack))
		{
			if (!rocketPackOnBack.character.refs.movement.rocketLit)
			{
				return !rocketPackOnBack.character.refs.movement.rocketActive;
			}
			return false;
		}
		return false;
	}

	public void ReleaseInteract(Character interactor)
	{
	}
}
