using UnityEngine;
using Zorro.Core;

public class CharacterInteractible : MonoBehaviour, IInteractibleConstant, IInteractible
{
	public Character character;

	private CannibalismSetting localCannibalismSetting;

	public bool holdOnFinish { get; }

	private void Start()
	{
		character = ((Component)this).GetComponent<Character>();
		localCannibalismSetting = GameHandler.Instance.SettingsHandler.GetSetting<CannibalismSetting>();
	}

	public Vector3 Center()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return character.Center;
	}

	public string GetInteractionText()
	{
		if (CarriedByLocalCharacter())
		{
			return LocalizedText.GetText("DROP").Replace("#", GetName());
		}
		if (IsCannibal())
		{
			return LocalizedText.GetText("EAT");
		}
		if (CanBeCarried())
		{
			return LocalizedText.GetText("CARRY").Replace("#", GetName());
		}
		return "";
	}

	private bool IsCannibal()
	{
		if (character.isBot)
		{
			return false;
		}
		return character.refs.customization.isCannibalizable;
	}

	public string GetSecondaryInteractionText()
	{
		if (HasItemCanUseOnFriend(out var currentItem))
		{
			return GetItemPrompt(currentItem);
		}
		return "";
	}

	public string GetItemPrompt(Item item)
	{
		return LocalizedText.GetText(item.UIData.secondaryInteractPrompt).Replace("#targetchar", GetName());
	}

	public string GetName()
	{
		return character.characterName;
	}

	private bool CarriedByLocalCharacter()
	{
		if (Object.op_Implicit((Object)(object)character.data.carrier))
		{
			return (Object)(object)character.data.carrier == (Object)(object)Character.localCharacter;
		}
		return false;
	}

	private bool CanBeCarried()
	{
		if (character.isBot)
		{
			return false;
		}
		if (character.data.fullyPassedOut && !character.data.dead)
		{
			return !Object.op_Implicit((Object)(object)character.data.carrier);
		}
		return false;
	}

	private bool HasItemCanUseOnFriend(out Item currentItem)
	{
		if (!character.data.dead && (Object)(object)character != (Object)(object)Character.localCharacter && Object.op_Implicit((Object)(object)Character.localCharacter.data.currentItem) && Character.localCharacter.data.currentItem.canUseOnFriend)
		{
			currentItem = Character.localCharacter.data.currentItem;
			return true;
		}
		currentItem = null;
		return false;
	}

	public Transform GetTransform()
	{
		return character.GetBodypart(BodypartType.Torso).transform;
	}

	public void HoverEnter()
	{
	}

	public void HoverExit()
	{
	}

	public void Interact(Character interactor)
	{
		if (CarriedByLocalCharacter())
		{
			interactor.refs.carriying.Drop(character);
		}
		else if (!IsCannibal() && CanBeCarried())
		{
			interactor.refs.carriying.StartCarry(character);
		}
	}

	public bool IsInteractible(Character interactor)
	{
		if (character.isBot)
		{
			return false;
		}
		if (IsPrimaryInteractible(interactor))
		{
			return true;
		}
		return IsSecondaryInteractible(interactor);
	}

	public bool IsPrimaryInteractible(Character interactor)
	{
		if (character.refs.customization.isCannibalizable)
		{
			return true;
		}
		if (CarriedByLocalCharacter())
		{
			return true;
		}
		if (CanBeCarried())
		{
			return true;
		}
		return false;
	}

	public bool IsSecondaryInteractible(Character interactor)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (HasItemCanUseOnFriend(out var currentItem))
		{
			if (character.data.fullyPassedOut)
			{
				return true;
			}
			Vector3 val = HelperFunctions.ZeroY(character.data.lookDirection);
			Vector3 val2 = HelperFunctions.ZeroY(interactor.data.lookDirection);
			float num = Vector3.Angle(val, -val2);
			if (currentItem.overrideFeedAngle)
			{
				if (num > currentItem.overrideFeedAngleMinMax.y || num < currentItem.overrideFeedAngleMinMax.x)
				{
					return false;
				}
			}
			else if (num > Interaction.instance.maxCharacterInteractAngle)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	private void GetEaten(Character eater)
	{
		if (eater.IsLocal)
		{
			character.DieInstantly();
			eater.refs.afflictions.SubtractStatus(CharacterAfflictions.STATUSTYPE.Hunger, 1f);
			eater.refs.afflictions.AddStatus(CharacterAfflictions.STATUSTYPE.Curse, 0.1f);
			Singleton<AchievementManager>.Instance.ThrowAchievement(ACHIEVEMENTTYPE.ResourcefulnessBadge);
		}
	}

	public bool IsConstantlyInteractable(Character interactor)
	{
		return character.refs.customization.isCannibalizable;
	}

	public float GetInteractTime(Character interactor)
	{
		return 3f;
	}

	public void Interact_CastFinished(Character interactor)
	{
		if (interactor.IsLocal && character.refs.customization.isCannibalizable)
		{
			GetEaten(interactor);
		}
	}

	public void CancelCast(Character interactor)
	{
	}

	public void ReleaseInteract(Character interactor)
	{
	}
}
