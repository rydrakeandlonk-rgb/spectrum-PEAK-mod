using TMPro;
using UnityEngine;

public class FontFallbackSwapper : MonoBehaviour
{
	public static FontFallbackSwapper instance;

	[Header("Main Base Font")]
	public TMP_FontAsset mainBaseFont;

	[Header("Chinese Fallbacks")]
	public TMP_FontAsset simplifiedChineseFont;

	public TMP_FontAsset traditionalChineseFont;

	private void Awake()
	{
		instance = this;
	}

	public void SwitchToSimplified()
	{
		SetFallbackChinese(simplifiedChineseFont);
	}

	public void SwitchToTraditional()
	{
		SetFallbackChinese(traditionalChineseFont);
	}

	private void SetFallbackChinese(TMP_FontAsset targetChineseFont)
	{
		if (!((Object)(object)mainBaseFont == (Object)null) && !((Object)(object)targetChineseFont == (Object)null))
		{
			mainBaseFont.fallbackFontAssetTable[1] = targetChineseFont;
			mainBaseFont.characterLookupTable.Clear();
			mainBaseFont.glyphLookupTable.Clear();
			mainBaseFont.ReadFontAssetDefinition();
			TMPro_EventManager.ON_FONT_PROPERTY_CHANGED(true, (Object)(object)mainBaseFont);
		}
	}
}
