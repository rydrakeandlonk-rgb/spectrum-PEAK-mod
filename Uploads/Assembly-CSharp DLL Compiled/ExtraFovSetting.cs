using Unity.Mathematics;
using Zorro.Settings;

public class ExtraFovSetting : FloatSetting, IExposedSetting
{
	public override void ApplyValue()
	{
	}

	protected override float GetDefaultValue()
	{
		return 40f;
	}

	protected override float2 GetMinMaxValue()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new float2(0f, 50f);
	}

	public string GetDisplayName()
	{
		return "Climbing extra field of view";
	}

	public string GetCategory()
	{
		return "General";
	}
}
