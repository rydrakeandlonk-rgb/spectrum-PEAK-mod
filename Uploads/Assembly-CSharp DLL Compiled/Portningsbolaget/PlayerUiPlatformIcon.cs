using Portningsbolaget.Platforms;
using UnityEngine;
using UnityEngine.UI;

namespace Portningsbolaget;

public class PlayerUiPlatformIcon : MonoBehaviour
{
	public Image Image;

	public Sprite PlaystationIcon;

	public Sprite GenericIcon;

	private void Awake()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		PlatformFamily currentPlatform = PlatformUtility.CurrentPlatform;
		((Component)this).gameObject.SetActive((int)currentPlatform == 32);
	}

	public void Initialize(PlatformFamily platform)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		Image.sprite = (((int)platform == 32) ? PlaystationIcon : GenericIcon);
	}
}
