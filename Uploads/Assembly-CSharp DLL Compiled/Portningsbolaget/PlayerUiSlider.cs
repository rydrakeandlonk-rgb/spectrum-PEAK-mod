using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Zorro.ControllerSupport;

namespace Portningsbolaget;

public class PlayerUiSlider : MonoBehaviour
{
	public Slider slider;

	public float sliderChangeAmount = 0.1f;

	[Header("Left Glyphs")]
	public Image leftGlyph;

	public Sprite leftXboxGlyph;

	public Sprite leftPlaystationGlyph;

	public Sprite leftSwitchGlyph;

	public Sprite leftSteamdeckGlyph;

	[Header("Right Glyphs")]
	public Image rightGlyph;

	public Sprite rightXboxGlyph;

	public Sprite rightPlaystationGlyph;

	public Sprite rightSwitchGlyph;

	public Sprite rightSteamdeckGlyph;

	[Space]
	public UnityEvent onInteractable;

	public UnityEvent onUninteractable;

	private float m_sliderValue;

	private float m_sliderWidth;

	private float m_sliderWidthOffset;

	private Axis m_axis;

	private RectTransform m_sliderRect;

	private bool m_muteToggled;

	private PlayerUI m_playerUI;

	public bool Interactable { get; private set; }

	private void Awake()
	{
	}

	public void Initialize(PlayerUI playerUI)
	{
		m_playerUI = playerUI;
	}

	public void UpdateGlyph()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected I4, but got Unknown
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Invalid comparison between Unknown and I4
		if (Interactable && !((Object)(object)leftGlyph == (Object)null) && !((Object)(object)rightGlyph == (Object)null))
		{
			GamepadType gamepadType = InputHandler.GetGamepadType();
			switch ((int)gamepadType)
			{
			default:
				leftGlyph.sprite = leftXboxGlyph;
				rightGlyph.sprite = rightXboxGlyph;
				break;
			case 1:
				leftGlyph.sprite = leftXboxGlyph;
				rightGlyph.sprite = rightXboxGlyph;
				break;
			case 2:
			case 3:
				leftGlyph.sprite = leftPlaystationGlyph;
				rightGlyph.sprite = rightPlaystationGlyph;
				break;
			case 5:
				leftGlyph.sprite = leftSwitchGlyph;
				rightGlyph.sprite = rightSwitchGlyph;
				break;
			case 4:
				leftGlyph.sprite = leftSteamdeckGlyph;
				rightGlyph.sprite = rightSteamdeckGlyph;
				break;
			}
			InputScheme currentUsedInputScheme = InputHandler.GetCurrentUsedInputScheme();
			bool active = Interactable && (int)currentUsedInputScheme == 1;
			((Component)leftGlyph).gameObject.SetActive(active);
			((Component)rightGlyph).gameObject.SetActive(active);
		}
	}

	public void SetInteractable(bool interactable)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		Interactable = interactable;
		((Selectable)slider).interactable = interactable;
		float num = (interactable ? (m_sliderWidth - m_sliderWidthOffset) : m_sliderWidth);
		RectTransform sliderRect = m_sliderRect;
		if (sliderRect != null)
		{
			sliderRect.SetSizeWithCurrentAnchors(m_axis, num);
		}
		Image val = leftGlyph;
		if (val != null)
		{
			((Component)val).gameObject.SetActive(interactable);
		}
		Image val2 = rightGlyph;
		if (val2 != null)
		{
			((Component)val2).gameObject.SetActive(interactable);
		}
		if (Interactable)
		{
			UnityEvent val3 = onInteractable;
			if (val3 != null)
			{
				val3.Invoke();
			}
		}
		else
		{
			UnityEvent val4 = onUninteractable;
			if (val4 != null)
			{
				val4.Invoke();
			}
		}
	}

	public void ToggleMute()
	{
		m_muteToggled = true;
		if (slider.value > 0f)
		{
			UpdateSliderValue();
			slider.value = 0f;
		}
		else
		{
			slider.value = m_sliderValue;
		}
	}

	public void DecreaseVolume()
	{
		Slider val = slider;
		val.value -= sliderChangeAmount;
		UpdateSliderValue();
	}

	public void IncreaseVolume()
	{
		Slider val = slider;
		val.value += sliderChangeAmount;
		UpdateSliderValue();
	}

	private void UpdateSliderValue()
	{
		m_sliderValue = Mathf.Clamp(slider.value, sliderChangeAmount, slider.maxValue);
	}
}
