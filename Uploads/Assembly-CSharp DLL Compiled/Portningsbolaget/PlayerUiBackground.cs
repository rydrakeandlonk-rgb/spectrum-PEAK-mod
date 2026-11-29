using UnityEngine;
using UnityEngine.UI;

namespace Portningsbolaget;

public class PlayerUiBackground : MonoBehaviour
{
	public Image image;

	public Color normalColor = Color.clear;

	public Color selectedColor = Color.black;

	public Color interactiveColor = Color.grey;

	private void OnDisable()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		((Graphic)image).color = normalColor;
		((Behaviour)image).enabled = false;
	}

	public void SetState(bool selected, bool interactive)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (interactive)
		{
			((Graphic)image).color = interactiveColor;
		}
		else if (selected)
		{
			((Graphic)image).color = selectedColor;
		}
		else
		{
			((Graphic)image).color = normalColor;
		}
		((Behaviour)image).enabled = selected | interactive;
	}

	public PlayerUiBackground()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
	}
}
