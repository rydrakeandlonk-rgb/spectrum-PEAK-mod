using System;
using UnityEngine;

public class Action_ConstructableScoutCannonScroll : ItemActionBase
{
	public Constructable constructable;

	public float angleAmount = 5f;

	public float maxAngle;

	protected override void Subscribe()
	{
		Item item = base.item;
		item.OnScrolledMouseOnly = (Action<float>)Delegate.Combine(item.OnScrolledMouseOnly, new Action<float>(Scrolled));
		Item item2 = base.item;
		item2.OnScrollBackwardPressed = (Action)Delegate.Combine(item2.OnScrollBackwardPressed, new Action(ScrollLeft));
		Item item3 = base.item;
		item3.OnScrollForwardPressed = (Action)Delegate.Combine(item3.OnScrollForwardPressed, new Action(ScrollRight));
	}

	protected override void Unsubscribe()
	{
		Item item = base.item;
		item.OnScrolledMouseOnly = (Action<float>)Delegate.Remove(item.OnScrolledMouseOnly, new Action<float>(Scrolled));
		Item item2 = base.item;
		item2.OnScrollBackwardPressed = (Action)Delegate.Remove(item2.OnScrollBackwardPressed, new Action(ScrollLeft));
		Item item3 = base.item;
		item3.OnScrollForwardPressed = (Action)Delegate.Remove(item3.OnScrollForwardPressed, new Action(ScrollRight));
	}

	private void ScrollLeft()
	{
		Scrolled(-1f);
	}

	private void ScrollRight()
	{
		Scrolled(1f);
	}

	private void Scrolled(float value)
	{
		if ((Object)(object)constructable != (Object)null && (Object)(object)constructable.currentPreview != (Object)null)
		{
			constructable.angleOffset += value * angleAmount;
			constructable.angleOffset = Mathf.Clamp(constructable.angleOffset, 0f - maxAngle, maxAngle);
			constructable.UpdateAngle();
		}
	}
}
