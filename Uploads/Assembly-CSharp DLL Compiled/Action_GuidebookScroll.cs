using System;
using UnityEngine;

public class Action_GuidebookScroll : ItemActionBase
{
	private Guidebook guidebook;

	private void Awake()
	{
		guidebook = ((Component)this).GetComponent<Guidebook>();
	}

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
		if (Object.op_Implicit((Object)(object)guidebook) && guidebook.isOpen)
		{
			if (value < 0f)
			{
				guidebook.FlipPageLeft();
			}
			else if (value > 0f)
			{
				guidebook.FlipPageRight();
			}
		}
	}
}
