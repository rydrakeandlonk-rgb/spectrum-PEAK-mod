using Unity.Mathematics;
using Zorro.Settings;

public class FovSetting : FloatSetting, IExposedSetting
{
	public override void ApplyValue()
	{
	}

	protected override float GetDefaultValue()
	{
		return 70f;
	}

	protected override float2 GetMinMaxValue()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new float2(60f, 100f);
	}

	public string GetDisplayName()
	{
		return "Field of view";
	}

	public string GetCategory()
	{
		return "General";
	}
}
