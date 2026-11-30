using UnityEngine;

public class ScoutCannonFuse : MonoBehaviour, IInteractibleConstant, IInteractible
{
	public ScoutCannon scoutCannon;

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
		scoutCannon.Light();
	}

	public bool IsConstantlyInteractable(Character interactor)
	{
		return !scoutCannon.lit;
	}

	public bool IsInteractible(Character interactor)
	{
		return true;
	}

	public void ReleaseInteract(Character interactor)
	{
	}
}
