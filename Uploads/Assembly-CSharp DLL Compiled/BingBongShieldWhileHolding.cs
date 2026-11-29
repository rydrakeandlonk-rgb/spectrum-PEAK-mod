using Peak.Afflictions;
using UnityEngine;

public class BingBongShieldWhileHolding : ItemComponent
{
	private bool wasHeldByLocal;

	private float tick;

	private void Start()
	{
		TryApplyInvincibility();
	}

	private void Update()
	{
		tick += Time.deltaTime;
		if (tick >= 1.5f)
		{
			TryApplyInvincibility();
			item.WasActive();
			tick = 0f;
		}
		if (!wasHeldByLocal && Object.op_Implicit((Object)(object)Character.localCharacter) && (Object)(object)Character.localCharacter.data.currentItem == (Object)(object)item)
		{
			wasHeldByLocal = true;
		}
	}

	private void TryApplyInvincibility()
	{
		if (Object.op_Implicit((Object)(object)Character.localCharacter) && (Object)(object)Character.localCharacter.data.currentItem == (Object)(object)item)
		{
			Character.localCharacter.refs.afflictions.AddAffliction(new Affliction_BingBongShield
			{
				totalTime = 2f
			});
		}
	}

	private void OnDestroy()
	{
		if (wasHeldByLocal)
		{
			Character.localCharacter.refs.afflictions.RemoveAffliction(Affliction.AfflictionType.BingBongShield);
		}
	}

	public override void OnInstanceDataSet()
	{
	}
}
