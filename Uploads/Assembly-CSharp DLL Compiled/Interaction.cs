using Peak;
using UnityEngine;

[DefaultExecutionOrder(600)]
public class Interaction : MonoBehaviour
{
	public float distance = 2f;

	public float area = 0.5f;

	public float maxCharacterInteractAngle = 90f;

	public static Interaction instance;

	public IInteractible currentHovered;

	public IInteractibleConstant currentHeldInteractible;

	public float currentConstantInteractableTime;

	private float _cihf;

	public RaycastHit[] sphereCastResults = new RaycastHit[100];

	internal IInteractible bestInteractable;

	[SerializeField]
	internal CharacterInteractible bestCharacter;

	[HideInInspector]
	public bool readyToInteract = true;

	[HideInInspector]
	public bool readyToReleaseInteract = true;

	[SerializeField]
	private string bestInteractableName;

	private IInteractibleConstant previousHeldInteractible;

	private const float k_RoughRadiusScoutHead = 0.65f;

	private RaycastHit[] rayHitCache = new RaycastHit[64];

	public float currentInteractableHeldTime
	{
		get
		{
			return _cihf;
		}
		set
		{
			_cihf = value;
		}
	}

	public float constantInteractableProgress => currentInteractableHeldTime / currentConstantInteractableTime;

	private bool canInteract
	{
		get
		{
			if (!Character.localCharacter.data.passedOut && !Character.localCharacter.data.fullyPassedOut && Character.localCharacter.CanDoInput())
			{
				return !Object.op_Implicit((Object)(object)Character.localCharacter.data.currentStickyItem);
			}
			return false;
		}
	}

	public bool hasValidTargetCharacter => (Object)(object)bestCharacter != (Object)null;

	private void Awake()
	{
		instance = this;
	}

	private void LateUpdate()
	{
		currentHovered = null;
		if (Object.op_Implicit((Object)(object)Character.localCharacter))
		{
			if (!canInteract)
			{
				bestInteractable = null;
				bestCharacter = null;
			}
			else
			{
				DoInteractableRaycasts(out bestInteractable);
				bestCharacter = bestInteractable as CharacterInteractible;
				DoInteraction(bestInteractable);
			}
			bestInteractableName = ((bestInteractable == null) ? "null" : ((Object)((Component)bestInteractable.GetTransform()).gameObject).name);
			currentHovered = bestInteractable;
		}
	}

	private void DoInteraction(IInteractible interactable)
	{
		if (Character.localCharacter.input.interactWasReleased && interactable != null && currentHeldInteractible == interactable && readyToReleaseInteract)
		{
			if (interactable is IInteractibleConstant interactibleConstant)
			{
				interactibleConstant.ReleaseInteract(Character.localCharacter);
			}
			readyToReleaseInteract = false;
		}
		if (!Character.localCharacter.input.interactIsPressed)
		{
			readyToInteract = true;
			CancelHeldInteract(currentHeldInteractible);
		}
		else
		{
			if (readyToInteract && interactable != null)
			{
				readyToReleaseInteract = true;
				if (interactable is IInteractibleConstant interactibleConstant2 && interactibleConstant2.IsConstantlyInteractable(Character.localCharacter))
				{
					currentHeldInteractible = interactibleConstant2;
					currentConstantInteractableTime = interactibleConstant2.GetInteractTime(Character.localCharacter);
				}
				interactable.Interact(Character.localCharacter);
				readyToInteract = false;
				return;
			}
			if (Character.localCharacter.input.interactIsPressed && currentHeldInteractible != null)
			{
				if (interactable != currentHeldInteractible)
				{
					currentHeldInteractible = null;
				}
				else
				{
					currentInteractableHeldTime += Time.deltaTime;
					if (currentInteractableHeldTime >= currentConstantInteractableTime)
					{
						currentHeldInteractible.Interact_CastFinished(Character.localCharacter);
						readyToReleaseInteract = false;
						if (!currentHeldInteractible.holdOnFinish)
						{
							CancelHeldInteract(currentHeldInteractible);
						}
					}
				}
			}
		}
		if (currentHeldInteractible == null)
		{
			CancelHeldInteract(previousHeldInteractible ?? currentHeldInteractible);
		}
		previousHeldInteractible = currentHeldInteractible;
	}

	private bool TestItemsStuckToMe(out IInteractible interactableResult)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		interactableResult = null;
		float num = Vector3.Angle(Vector3.down, ((Component)MainCamera.instance).transform.forward);
		foreach (StickyItemComponent aLL_STUCK_ITEM in StickyItemComponent.ALL_STUCK_ITEMS)
		{
			float y = aLL_STUCK_ITEM.item.Center().y;
			if ((num <= 10f && y <= Character.localCharacter.Center.y) || (num >= 170f && y >= Character.localCharacter.Center.y))
			{
				interactableResult = aLL_STUCK_ITEM.item;
				return true;
			}
		}
		float num2 = float.MaxValue;
		foreach (ThornOnMe physicalThorn in Character.localCharacter.refs.afflictions.physicalThorns)
		{
			if (!physicalThorn.stuckIn || !physicalThorn.ICanAlwaysRemove)
			{
				continue;
			}
			Vector3 val = physicalThorn.Center();
			float y2 = val.y;
			if ((num <= 10f && y2 <= Character.localCharacter.Center.y) || (num >= 170f && y2 >= Character.localCharacter.Center.y))
			{
				interactableResult = physicalThorn;
			}
			else if (physicalThorn.isArrow)
			{
				Vector3 cameraPos = Character.localCharacter.GetCameraPos(0f);
				float num3 = Vector3.Angle(val - cameraPos, Character.localCharacter.data.lookDirection);
				if ((num3 < 45f || Vector3.Distance(val, cameraPos) < 0.65f) && num3 < num2)
				{
					num2 = num3;
					interactableResult = physicalThorn;
				}
			}
		}
		return interactableResult != null;
	}

	public void DoInteractableRaycasts(out IInteractible interactableResult, float overrideDistance = -1f, bool ignoreInteractable = false)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)Character.localCharacter.data.carriedPlayer != (Object)null && Character.localCharacter.refs.items.currentSelectedSlot.IsSome && Character.localCharacter.refs.items.currentSelectedSlot.Value == 3)
		{
			interactableResult = Character.localCharacter.data.carriedPlayer.refs.interactible;
			return;
		}
		float num = ((overrideDistance == -1f) ? distance : overrideDistance);
		Vector3 position = ((Component)MainCamera.instance).transform.position;
		Vector3 forward = ((Component)MainCamera.instance).transform.forward;
		bool isLookingAtStuckItem = TestItemsStuckToMe(out var interactableResult2);
		if (isLookingAtStuckItem && !(interactableResult2 is ArrowOnMe))
		{
			interactableResult = interactableResult2;
			return;
		}
		Ray val = new Ray(position, forward);
		int num2 = HelperFunctions.LineCheckAll(val.origin, val.origin + val.direction * num, HelperFunctions.LayerType.AllPhysical, rayHitCache, 0f, (QueryTriggerInteraction)2);
		IInteractible interactible = null;
		RaycastHit val2 = default;
		val2.distance = float.MaxValue;
		float num3 = num;
		for (int i = 0; i < num2; i++)
		{
			RaycastHit val3 = rayHitCache[i];
			if (val3.distance < num3 && !Character.localCharacter.refs.ragdoll.colliderList.Contains(val3.collider) && Object.op_Implicit((Object)(object)val3.transform) && (!Item.TryGetItemFromCollider(val3.collider, out var result) || !Object.op_Implicit((Object)(object)result) || !((Object)(object)result == (Object)(object)Character.localCharacter.data.currentItem)) && !HitAnArrow(val3))
			{
				num3 = val3.distance;
				val2 = val3;
			}
		}
		if ((Object)(object)val2.collider != (Object)null)
		{
			IInteractible componentInParent = ((Component)val2.collider).GetComponentInParent<IInteractible>();
			if (componentInParent != null && (ignoreInteractable || componentInParent.IsInteractible(Character.localCharacter)))
			{
				interactible = componentInParent;
			}
		}
		if (interactible == null)
		{
			float num4 = float.MaxValue;
			int num5 = Physics.SphereCastNonAlloc(position + forward * (area / 2f), area, forward, sphereCastResults, Mathf.Min(val2.distance, num), LayerMask.op_Implicit(HelperFunctions.GetMask(HelperFunctions.LayerType.AllPhysical)), (QueryTriggerInteraction)2);
			for (int j = 0; j < num5; j++)
			{
				RaycastHit currentHit = sphereCastResults[j];
				if ((Item.TryGetItemFromCollider(currentHit.collider, out var result2) && Object.op_Implicit((Object)(object)result2) && (Object)(object)result2 == (Object)(object)Character.localCharacter.data.currentItem) || HitAnArrow(currentHit))
				{
					continue;
				}
				float num6 = Vector3.Angle(currentHit.point - position, forward);
				if (!(num6 < num4))
				{
					continue;
				}
				IInteractible componentInParent2 = ((Component)currentHit.collider).GetComponentInParent<IInteractible>();
				if (componentInParent2 != null && componentInParent2.IsInteractible(Character.localCharacter) && (!Item.TryGetItemFromCollider(currentHit.collider, out var result3) || !Object.op_Implicit((Object)(object)result3) || !((Object)(object)result3 == (Object)(object)Character.localCharacter.data.currentItem)))
				{
					RaycastHit val4 = HelperFunctions.LineCheck(val.origin, currentHit.point, HelperFunctions.LayerType.TerrainMap, 0f, (QueryTriggerInteraction)2);
					if ((Object)(object)val4.collider != (Object)null && ((Component)val4.collider).GetComponentInParent<IInteractible>() != componentInParent2)
					{
						Debug.DrawLine(val.origin, currentHit.point, Color.red);
						continue;
					}
					Debug.DrawLine(val.origin, currentHit.point, Color.green);
					num4 = num6;
					interactible = componentInParent2;
				}
			}
		}
		if ((interactible == null) & isLookingAtStuckItem)
		{
			interactableResult = interactableResult2;
		}
		else
		{
			interactableResult = interactible;
		}
		bool HitAnArrow(RaycastHit val5)
		{
			if (!isLookingAtStuckItem)
			{
				return false;
			}
			Transform parent = ((Component)val5.collider).transform.parent;
			ArrowOnMe arrowOnMe = default;
			if ((Object)(object)parent != (Object)null)
			{
				return ((Component)parent).TryGetComponent<ArrowOnMe>(ref arrowOnMe);
			}
			return false;
		}
	}

	private void CancelHeldInteract(IInteractibleConstant interactible)
	{
		interactible?.CancelCast(Character.localCharacter);
		currentInteractableHeldTime = 0f;
		currentHeldInteractible = null;
	}
}
