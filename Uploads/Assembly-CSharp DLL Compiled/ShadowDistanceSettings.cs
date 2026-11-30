using System.Collections.Generic;
using UnityEngine.Localization;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Zorro.Settings;

public class ShadowDistanceSettings : CustomLocalizedEnumSetting<ShadowDistanceSettings.ShadowDistanceQuality>, IExposedSetting
{
	public enum ShadowDistanceQuality
	{
		High,
		Medium,
		Low,
		Off
	}

	public override void ApplyValue()
	{
		RenderPipelineAsset currentRenderPipeline = GraphicsSettings.currentRenderPipeline;
		UniversalRenderPipelineAsset val = (UniversalRenderPipelineAsset)(object)((currentRenderPipeline is UniversalRenderPipelineAsset) ? currentRenderPipeline : null);
		if (val != null)
		{
			switch (((EnumSetting<ShadowDistanceQuality>)this).Value)
			{
			case ShadowDistanceQuality.High:
				val.shadowDistance = 200f;
				val.shadowCascadeCount = 2;
				break;
			case ShadowDistanceQuality.Medium:
				val.shadowDistance = 150f;
				val.shadowCascadeCount = 2;
				break;
			case ShadowDistanceQuality.Low:
				val.shadowDistance = 75f;
				val.shadowCascadeCount = 1;
				break;
			case ShadowDistanceQuality.Off:
				val.shadowDistance = 0f;
				val.shadowCascadeCount = 1;
				break;
			}
		}
	}

	protected override ShadowDistanceQuality GetDefaultValue()
	{
		if (SettingsHandler.IsOnSteamDeck)
		{
			return ShadowDistanceQuality.Low;
		}
		return ShadowDistanceQuality.Medium;
	}

	public override List<LocalizedString> GetLocalizedChoices()
	{
		return null;
	}

	public string GetDisplayName()
	{
		return "Shadow Distance";
	}

	public string GetCategory()
	{
		return "Graphics";
	}
}
