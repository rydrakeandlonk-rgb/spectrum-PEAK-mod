using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GamepadSlider : Slider
{
	private float customStepSize
	{
		get
		{
			if (!((Slider)this).wholeNumbers)
			{
				return ((Slider)this).maxValue * 0.05f;
			}
			return 1f;
		}
	}

	public override void OnMove(AxisEventData eventData)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected I4, but got Unknown
		if (!((UIBehaviour)this).IsActive() || !((Selectable)this).IsInteractable())
		{
			((Slider)this).OnMove(eventData);
			return;
		}
		MoveDirection moveDir = eventData.moveDir;
		switch ((int)moveDir)
		{
		case 0:
			if ((Object)(object)((Selectable)this).FindSelectableOnLeft() == (Object)null)
			{
				((Slider)this).Set(((Slider)this).value - customStepSize, true);
			}
			else
			{
				((Slider)this).OnMove(eventData);
			}
			break;
		case 2:
			if ((Object)(object)((Selectable)this).FindSelectableOnRight() == (Object)null)
			{
				((Slider)this).Set(((Slider)this).value + customStepSize, true);
			}
			else
			{
				((Slider)this).OnMove(eventData);
			}
			break;
		case 1:
			((Slider)this).OnMove(eventData);
			break;
		case 3:
			((Slider)this).OnMove(eventData);
			break;
		}
	}
}
