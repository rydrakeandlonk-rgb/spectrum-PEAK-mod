using Unity.Mathematics;
using UnityEngine;
using Zorro.Settings;

public class FPSCapSetting : FloatSetting, IExposedSetting
{
	public override void ApplyValue()
	{
		Application.targetFrameRate = Mathf.RoundToInt(((FloatSetting)this).Value);
	}

	public string GetDisplayName()
	{
		return "Max Framerate";
	}

	public string GetCategory()
	{
		return "Graphics";
	}

	protected override float GetDefaultValue()
	{
		return 400f;
	}

	protected override float2 GetMinMaxValue()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new float2(30f, 600f);
	}
}
