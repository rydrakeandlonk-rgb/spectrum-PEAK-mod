using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Rendering;
using Zorro.Settings;

public class TextureQualitySetting : CustomLocalizedEnumSetting<TextureQualitySetting.TextureQuality>, IExposedSetting
{
	public enum TextureQuality
	{
		Native,
		High,
		Medium,
		Low
	}

	public override void ApplyValue()
	{
		_ = GraphicsSettings.currentRenderPipeline;
		switch (((EnumSetting<TextureQuality>)this).Value)
		{
		case TextureQuality.Native:
			QualitySettings.globalTextureMipmapLimit = 0;
			break;
		case TextureQuality.High:
			QualitySettings.globalTextureMipmapLimit = 1;
			break;
		case TextureQuality.Medium:
			QualitySettings.globalTextureMipmapLimit = 2;
			break;
		case TextureQuality.Low:
			QualitySettings.globalTextureMipmapLimit = 3;
			break;
		}
	}

	protected override TextureQuality GetDefaultValue()
	{
		if (SettingsHandler.IsOnSteamDeck)
		{
			return TextureQuality.High;
		}
		return TextureQuality.Native;
	}

	public override List<LocalizedString> GetLocalizedChoices()
	{
		return null;
	}

	public string GetDisplayName()
	{
		return "Texture Quality";
	}

	public string GetCategory()
	{
		return "Graphics";
	}
}
