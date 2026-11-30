using UnityEngine;

public class ThornOnMe : MonoBehaviour, IInteractibleConstant, IInteractible
{
	public int type;

	[HideInInspector]
	public Character character;

	[SerializeField]
	private int thornDamage;

	public bool stuckIn;

	public bool visibleLocally;

	private float popOutTime;

	public bool popsOutAutomatically;

	public float popOutTimeSolo;

	public float popOutTimeMulti;

	private MaterialPropertyBlock mpb;

	public Renderer mainRenderer;

	public bool addStatusOnRemove;

	public CharacterAfflictions.STATUSTYPE statusToAddOnRemove;

	public float statusToAddOnRemoveAmt;

	public float bonusInteractAngle = 15f;

	public Transform moveToLocalParent;

	public string displayNameIndex;

	public bool isThorn => type == 0;

	public bool isArrow => type == 1;

	public virtual bool ICanAlwaysRemove => false;

	public bool holdOnFinish => false;

	public int GetThornDamage()
	{
		return Mathf.RoundToInt((float)thornDamage * Ascents.etcDamageMultiplier);
	}

	private void OnEnable()
	{
		if ((Object)(object)mainRenderer == (Object)null)
		{
			AddPropertyBlock();
		}
	}

	public virtual void OnPulledOut(bool removedByPlayer)
	{
		if (character.IsLocal && addStatusOnRemove)
		{
			character.refs.afflictions.AddStatus(statusToAddOnRemove, statusToAddOnRemoveAmt);
		}
	}

	private float GetPopOutTime(bool solo)
	{
		if (!popsOutAutomatically)
		{
			return float.PositiveInfinity;
		}
		if (!solo)
		{
			return popOutTimeMulti;
		}
		return popOutTimeSolo;
	}

	public bool ShouldPopOut()
	{
		if (stuckIn)
		{
			return Time.time > popOutTime;
		}
		return false;
	}

	public void EnableThorn()
	{
		if (!character.IsLocal || visibleLocally)
		{
			((Component)this).gameObject.SetActive(true);
		}
		stuckIn = true;
		popOutTime = Time.time + GetPopOutTime(Character.AllCharacters.Count == 1);
	}

	public void DisableThorn()
	{
		((Component)this).gameObject.SetActive(false);
		stuckIn = false;
	}

	public bool IsValidToSpawn()
	{
		if (isThorn)
		{
			return true;
		}
		if (Character.AllCharacters.Count > 1)
		{
			return true;
		}
		return visibleLocally;
	}

	public bool IsInteractible(Character interactor)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (interactor.IsStuck())
		{
			return false;
		}
		if (type == 1)
		{
			return true;
		}
		float num = Vector3.Angle(((Component)this).transform.position - ((Component)MainCamera.instance).transform.position, ((Component)MainCamera.instance).transform.forward);
		float num2 = ((Character.AllCharacters.Count == 1 || (Object)(object)interactor != (Object)(object)character) ? 15f : 0f);
		if (num > 5f + num2)
		{
			return false;
		}
		return true;
	}

	public void Interact(Character interactor)
	{
	}

	private void AddPropertyBlock()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		mpb = new MaterialPropertyBlock();
		mainRenderer = (Renderer)(object)((Component)this).GetComponentInChildren<MeshRenderer>();
		if (!Object.op_Implicit((Object)(object)mainRenderer))
		{
			mainRenderer = (Renderer)(object)((Component)this).GetComponentInChildren<SkinnedMeshRenderer>();
		}
		mainRenderer.GetPropertyBlock(mpb);
	}

	public void HoverEnter()
	{
		mpb.SetFloat(Item.PROPERTY_INTERACTABLE, 1f);
		mainRenderer.SetPropertyBlock(mpb);
	}

	public void HoverExit()
	{
		mpb.SetFloat(Item.PROPERTY_INTERACTABLE, 0f);
		mainRenderer.SetPropertyBlock(mpb);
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
		return LocalizedText.GetText("REMOVE");
	}

	public string GetName()
	{
		return LocalizedText.GetText(displayNameIndex);
	}

	public bool IsConstantlyInteractable(Character interactor)
	{
		return true;
	}

	public float GetInteractTime(Character interactor)
	{
		if (Character.AllCharacters.Count != 1 && !((Object)(object)interactor != (Object)(object)character))
		{
			return 3f;
		}
		return 1f;
	}

	public void Interact_CastFinished(Character interactor)
	{
		character.refs.afflictions.RemoveThorn(this, removedByPlayer: true);
	}

	public void CancelCast(Character interactor)
	{
	}

	public void ReleaseInteract(Character interactor)
	{
	}
}
