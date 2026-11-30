using UnityEngine;

public class TriggerOnInteract : MonoBehaviour, IInteractible
{
	private MaterialPropertyBlock mpb;

	public string interactText;

	public TriggerEvent triggerEvent;

	public string interactableName;

	private void Awake()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		mpb = new MaterialPropertyBlock();
	}

	public bool IsInteractible(Character interactor)
	{
		return true;
	}

	public void Interact(Character interactor)
	{
		triggerEvent.TriggerEntered();
	}

	public void HoverEnter()
	{
		if (mpb != null)
		{
			mpb.SetFloat(Item.PROPERTY_INTERACTABLE, 1f);
			((Renderer)((Component)this).GetComponentInChildren<MeshRenderer>()).SetPropertyBlock(mpb);
		}
	}

	public void HoverExit()
	{
		if (mpb != null)
		{
			mpb.SetFloat(Item.PROPERTY_INTERACTABLE, 0f);
			((Renderer)((Component)this).GetComponentInChildren<MeshRenderer>()).SetPropertyBlock(mpb);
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
		return LocalizedText.GetText("PICKUP");
	}

	public string GetName()
	{
		return interactableName;
	}
}
