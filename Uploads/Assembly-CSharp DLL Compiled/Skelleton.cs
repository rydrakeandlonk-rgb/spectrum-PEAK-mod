using Photon.Pun;
using UnityEngine;
using Zorro.Core;

public class Skelleton : MonoBehaviour, IInteractibleConstant, IInteractible
{
	[SerializeField]
	private Character spawnedFromCharacter;

	public Transform hip;

	public float revivalTime;

	public bool holdOnFinish { get; }

	public void SpawnSkelly(Character target)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		spawnedFromCharacter = target;
		Bodypart[] componentsInChildren = ((Component)((Component)this).transform).GetComponentsInChildren<Bodypart>();
		foreach (Bodypart bodypart in componentsInChildren)
		{
			Bodypart bodypart2 = target.GetBodypart(bodypart.partType);
			if (!((Object)(object)bodypart2 == (Object)null))
			{
				bodypart.transform.position = bodypart2.transform.position;
				bodypart.transform.rotation = bodypart2.transform.rotation;
			}
		}
	}

	private void Update()
	{
		if (Object.op_Implicit((Object)(object)spawnedFromCharacter) && !spawnedFromCharacter.data.dead && spawnedFromCharacter.data.isSkeleton)
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
		}
	}

	public void SetCharacter(Character character)
	{
		spawnedFromCharacter = character;
	}

	private bool CharacterHasBook(Character character)
	{
		Item currentItem = character.data.currentItem;
		if ((Object)(object)currentItem == (Object)null)
		{
			return false;
		}
		if (((Component)currentItem).gameObject.CompareTag("BookOfBones") && currentItem.GetData<OptionableIntItemData>(DataEntryKey.ItemUses).Value > 0)
		{
			return true;
		}
		return false;
	}

	public bool IsInteractible(Character interactor)
	{
		return CharacterHasBook(interactor);
	}

	public void Interact(Character interactor)
	{
		Item currentItem = interactor.data.currentItem;
		if (!((Object)(object)currentItem == (Object)null) && ((Component)currentItem).gameObject.CompareTag("BookOfBones"))
		{
			((Component)currentItem).GetComponent<Action_BookOfBonesAnim>()?.Open(usingOnSkeleton: true);
		}
	}

	public void HoverEnter()
	{
	}

	public void HoverExit()
	{
	}

	public Vector3 Center()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return ((Component)hip).transform.position;
	}

	public Transform GetTransform()
	{
		return ((Component)this).transform;
	}

	public string GetInteractionText()
	{
		return LocalizedText.GetText("REVIVE_BOOKOFBONES");
	}

	public string GetName()
	{
		if ((Object)(object)spawnedFromCharacter != (Object)null)
		{
			return LocalizedText.GetText("NAME_SKELETON_PLAYER").Replace("#", spawnedFromCharacter.characterName.ToUpper());
		}
		return LocalizedText.GetText("NAME_SKELETON");
	}

	public bool IsConstantlyInteractable(Character interactor)
	{
		return CharacterHasBook(interactor);
	}

	public float GetInteractTime(Character interactor)
	{
		return revivalTime;
	}

	public void Interact_CastFinished(Character interactor)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)spawnedFromCharacter))
		{
			spawnedFromCharacter.data.SetSkeleton(active: true);
			if (interactor.IsLocal)
			{
				Singleton<AchievementManager>.Instance.AddToRunBasedInt(RUNBASEDVALUETYPE.ScoutsResurrected, 1);
			}
			((MonoBehaviourPun)spawnedFromCharacter).photonView.RPC("RPCA_ReviveAtPosition", (RpcTarget)0, new object[3]
			{
				((Component)hip).transform.position + ((Component)this).transform.up * 1f,
				true,
				(int)MapHandler.CurrentSegmentNumber
			});
			ReleaseInteract(interactor);
			Action_ReduceUses action_ReduceUses = default;
			if (Object.op_Implicit((Object)(object)interactor.data.currentItem) && ((Component)interactor.data.currentItem).TryGetComponent<Action_ReduceUses>(ref action_ReduceUses))
			{
				action_ReduceUses.RunAction();
			}
			if (interactor.IsLocal)
			{
				Singleton<AchievementManager>.Instance.ThrowAchievement(ACHIEVEMENTTYPE.AppliedEsotericaBadge);
			}
		}
	}

	public void CancelCast(Character interactor)
	{
	}

	public void ReleaseInteract(Character interactor)
	{
		Item currentItem = interactor.data.currentItem;
		if (!((Object)(object)currentItem == (Object)null) && ((Component)currentItem).gameObject.CompareTag("BookOfBones"))
		{
			((Component)currentItem).GetComponent<Action_BookOfBonesAnim>()?.Close();
		}
	}
}
