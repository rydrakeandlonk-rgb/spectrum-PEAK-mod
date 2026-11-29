using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Zorro.ControllerSupport;

namespace Portningsbolaget;

public class PlayerUiButton : MonoBehaviour
{
	public Button button;

	public TMP_Text label;

	[Header("Glyphs")]
	public Image glyph;

	public Sprite xboxGlyph;

	public Sprite playstationGlyph;

	public Sprite switchGlyph;

	public Sprite steamdeckGlyph;

	[Space]
	public UnityEvent onInteractable;

	public UnityEvent onUninteractable;

	public bool Interactable { get; private set; }

	public void UpdateGlyph()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected I4, but got Unknown
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Invalid comparison between Unknown and I4
		if (Interactable && !((Object)(object)glyph == (Object)null))
		{
			GamepadType gamepadType = InputHandler.GetGamepadType();
			switch ((int)gamepadType)
			{
			default:
				glyph.sprite = xboxGlyph;
				break;
			case 1:
				glyph.sprite = xboxGlyph;
				break;
			case 2:
			case 3:
				glyph.sprite = playstationGlyph;
				break;
			case 5:
				glyph.sprite = switchGlyph;
				break;
			case 4:
				glyph.sprite = steamdeckGlyph;
				break;
			}
			InputScheme currentUsedInputScheme = InputHandler.GetCurrentUsedInputScheme();
			((Component)glyph).gameObject.SetActive(Interactable && (int)currentUsedInputScheme == 1);
		}
	}

	public void SetInteractable(bool interactable)
	{
		Interactable = interactable;
		((Selectable)button).interactable = interactable;
		Image val = glyph;
		if (val != null)
		{
			((Component)val).gameObject.SetActive(interactable);
		}
		if (Interactable)
		{
			UnityEvent val2 = onInteractable;
			if (val2 != null)
			{
				val2.Invoke();
			}
		}
		else
		{
			UnityEvent val3 = onUninteractable;
			if (val3 != null)
			{
				val3.Invoke();
			}
		}
	}

	public void SetLabel(string text)
	{
		if ((Object)(object)label != (Object)null)
		{
			label.text = text;
		}
	}
}
