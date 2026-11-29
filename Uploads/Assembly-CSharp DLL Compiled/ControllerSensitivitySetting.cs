using Unity.Mathematics;
using Zorro.Settings;

public class ControllerSensitivitySetting : FloatSetting, IExposedSetting
{
	public override void ApplyValue()
	{
	}

	protected override float GetDefaultValue()
	{
		return 2f;
	}

	protected override float2 GetMinMaxValue()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return new float2(0.1f, 5f);
	}

	public string GetDisplayName()
	{
		return "Controller Sensitivity";
	}

	public string GetCategory()
	{
		return "Controls";
	}

	public override DisplayType GetDisplayType()
	{
		return (DisplayType)1;
	}
}
