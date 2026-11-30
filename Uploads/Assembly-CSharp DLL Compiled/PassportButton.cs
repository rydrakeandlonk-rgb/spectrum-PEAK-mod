using UnityEngine;
using UnityEngine.UI;

public class PassportButton : MonoBehaviour
{
	public Button button;

	public PassportManager manager;

	public RawImage icon;

	public RawImage lockedIcon;

	public Image border;

	private CustomizationOption currentOption;

	private int currentIndex;

	public Material eyeMaterial;

	public void SetButton(CustomizationOption option, int index)
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)option != (Object)null)
		{
			((Component)this).gameObject.SetActive(true);
			if (option.IsLocked && !manager.testUnlockAll)
			{
				((Component)lockedIcon).gameObject.SetActive(true);
				((Component)icon).gameObject.SetActive(false);
			}
			else
			{
				((Component)lockedIcon).gameObject.SetActive(false);
				((Component)icon).gameObject.SetActive(true);
				icon.texture = option.texture;
				if (option.type == Customization.Type.Skin)
				{
					((Graphic)icon).color = option.color;
				}
				else
				{
					((Graphic)icon).color = Color.white;
				}
				if (option.type == Customization.Type.Eyes)
				{
					((Graphic)icon).material = eyeMaterial;
				}
				else
				{
					((Graphic)icon).material = null;
				}
			}
		}
		else
		{
			((Component)this).gameObject.SetActive(false);
		}
		currentOption = option;
		currentIndex = index;
	}

	public void Click()
	{
		if (!currentOption.IsLocked || manager.testUnlockAll)
		{
			manager.SetOption(currentOption, currentIndex);
		}
	}
}
