using System;
using UnityEngine;

public class Actions_Binoculars : ItemActionBase
{
	public Action_ShowBinocularOverlay binocOverlay;

	public CameraOverride_Binoculars cameraOverride;

	public float scrollSpeed = 2f;

	public float scrollSpeedButton = 2f;

	protected override void Subscribe()
	{
		Item item = base.item;
		item.OnScrolledMouseOnly = (Action<float>)Delegate.Combine(item.OnScrolledMouseOnly, new Action<float>(Scrolled));
		Item item2 = base.item;
		item2.OnScrollForwardHeld = (Action)Delegate.Combine(item2.OnScrollForwardHeld, new Action(ScrollForwardHeld));
		Item item3 = base.item;
		item3.OnScrollBackwardHeld = (Action)Delegate.Combine(item3.OnScrollBackwardHeld, new Action(ScrollBackwardHeld));
	}

	protected override void Unsubscribe()
	{
		Item item = base.item;
		item.OnScrolledMouseOnly = (Action<float>)Delegate.Remove(item.OnScrolledMouseOnly, new Action<float>(Scrolled));
		Item item2 = base.item;
		item2.OnScrollForwardHeld = (Action)Delegate.Remove(item2.OnScrollForwardHeld, new Action(ScrollForwardHeld));
		Item item3 = base.item;
		item3.OnScrollBackwardHeld = (Action)Delegate.Remove(item3.OnScrollBackwardHeld, new Action(ScrollBackwardHeld));
	}

	private void ScrollForwardHeld()
	{
		if (binocOverlay.binocularsActive)
		{
			cameraOverride.AdjustFOV((0f - scrollSpeedButton) * Time.deltaTime);
		}
	}

	private void ScrollBackwardHeld()
	{
		if (binocOverlay.binocularsActive)
		{
			cameraOverride.AdjustFOV(scrollSpeedButton * Time.deltaTime);
		}
	}

	private void Scrolled(float value)
	{
		if (binocOverlay.binocularsActive)
		{
			cameraOverride.AdjustFOV((0f - value) * scrollSpeed);
		}
	}
}
