using System;
using System.Collections.Generic;
using UnityEngine.Localization;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Zorro.Settings;

public class RenderScaleSetting : CustomLocalizedEnumSetting<RenderScaleSetting.RenderScaleQuality>, IExposedSetting
{
	public enum RenderScaleQuality
	{
		Native,
		High,
		Medium,
		Low
	}

	public override void ApplyValue()
	{
		RenderPipelineAsset currentRenderPipeline = GraphicsSettings.currentRenderPipeline;
		UniversalRenderPipelineAsset val = (UniversalRenderPipelineAsset)(object)((currentRenderPipeline is UniversalRenderPipelineAsset) ? currentRenderPipeline : null);
		if (val != null)
		{
			val.renderScale = GetRenderScale(((EnumSetting<RenderScaleQuality>)this).Value);
			if (((EnumSetting<RenderScaleQuality>)this).Value == RenderScaleQuality.Native)
			{
				val.upscalingFilter = (UpscalingFilterSelection)1;
			}
			else
			{
				val.upscalingFilter = (UpscalingFilterSelection)4;
			}
		}
	}

	public float GetRenderScale(RenderScaleQuality quality)
	{
		return quality switch
		{
			RenderScaleQuality.Native => 1f, 
			RenderScaleQuality.High => 0.8f, 
			RenderScaleQuality.Medium => 0.4f, 
			RenderScaleQuality.Low => 0.2f, 
			_ => throw new ArgumentOutOfRangeException("quality", quality, null), 
		};
	}

	protected override RenderScaleQuality GetDefaultValue()
	{
		if (SettingsHandler.IsOnSteamDeck)
		{
			return RenderScaleQuality.Medium;
		}
		return RenderScaleQuality.Native;
	}

	public override List<LocalizedString> GetLocalizedChoices()
	{
		return null;
	}

	public string GetDisplayName()
	{
		return "Render Scale";
	}

	public string GetCategory()
	{
		return "Graphics";
	}
}
