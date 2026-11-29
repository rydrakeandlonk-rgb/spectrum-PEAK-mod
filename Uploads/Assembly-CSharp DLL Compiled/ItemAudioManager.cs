using UnityEngine;
using WebSocketSharp;

public class ItemAudioManager : MonoBehaviour
{
	private string prevUse;

	private Item prevItem;

	public AudioSource throwCharge;

	private Character character;

	[HideInInspector]
	public float finishTimer;

	private float increase;

	public SFX_Instance[] switchGeneric;

	private void Start()
	{
		character = ((Component)((Component)this).transform.root).GetComponent<Character>();
	}

	private void Update()
	{
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		character.refs.animator.SetBool("Eat", false);
		character.refs.animator.SetBool("Heal", false);
		character.refs.animator.SetBool("Drink", false);
		character.refs.animator.SetBool("Antidote", false);
		throwCharge.volume = Mathf.Lerp(throwCharge.volume, 0f, Time.deltaTime * 5f);
		throwCharge.pitch = Mathf.Lerp(throwCharge.pitch, 1f, Time.deltaTime * 5f);
		if (!string.IsNullOrEmpty(prevUse) && !Ext.IsNullOrEmpty(prevUse))
		{
			character.refs.animator.SetBool(prevUse, false);
		}
		if (!Object.op_Implicit((Object)(object)character.data.currentItem) && !string.IsNullOrEmpty(prevUse))
		{
			character.refs.animator.SetBool(prevUse, false);
		}
		if (character.refs.animator.GetBool("Consumed Item"))
		{
			finishTimer -= Time.deltaTime;
		}
		else
		{
			finishTimer = 0.25f;
		}
		if (finishTimer <= 0f)
		{
			character.refs.animator.SetBool("Consumed Item", false);
		}
		if (Object.op_Implicit((Object)(object)character.data.currentItem))
		{
			if (character.refs.items.throwChargeLevel > 0f)
			{
				throwCharge.volume = Mathf.Lerp(throwCharge.volume, 0.3f, Time.deltaTime * 10f);
				throwCharge.pitch = Mathf.Lerp(throwCharge.pitch, 2f + character.refs.items.throwChargeLevel * 3f, Time.deltaTime * 10f);
			}
			if ((Object)(object)prevItem != (Object)(object)character.data.currentItem)
			{
				for (int i = 0; i < switchGeneric.Length; i++)
				{
					switchGeneric[i].Play(((Component)this).transform.position);
				}
			}
			ItemUseFeedback itemUseFeedback = default;
			if (((Component)character.data.currentItem).TryGetComponent<ItemUseFeedback>(ref itemUseFeedback))
			{
				if ((Object)(object)prevItem != (Object)(object)character.data.currentItem)
				{
					SFX_Instance[] equip = itemUseFeedback.equip;
					for (int j = 0; j < equip.Length; j++)
					{
						equip[j].Play(((Component)this).transform.position);
					}
				}
				string useAnimation = itemUseFeedback.useAnimation;
				if (!string.IsNullOrEmpty(useAnimation))
				{
					if (character.data.currentItem.isUsingPrimary && character.data.currentItem.castProgress < 1f)
					{
						character.refs.animator.SetBool(useAnimation, true);
					}
					else
					{
						character.refs.animator.SetBool(useAnimation, false);
					}
				}
				prevUse = useAnimation;
			}
		}
		if (Object.op_Implicit((Object)(object)prevItem) && !Object.op_Implicit((Object)(object)character.data.currentItem))
		{
			for (int k = 0; k < switchGeneric.Length; k++)
			{
				switchGeneric[k].Play(((Component)this).transform.position);
			}
		}
		prevItem = character.data.currentItem;
	}
}
