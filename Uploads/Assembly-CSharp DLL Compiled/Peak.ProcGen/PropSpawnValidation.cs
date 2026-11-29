using System.Collections.Generic;
using UnityEngine;

namespace Peak.ProcGen;

public static class PropSpawnValidation
{
	public static readonly Dictionary<ValidationState, Color> ValidationColors = new Dictionary<ValidationState, Color>
	{
		{
			ValidationState.Unknown,
			Color.yellow
		},
		{
			ValidationState.Passed,
			Color.green
		},
		{
			ValidationState.Failed,
			Color.red
		}
	};

	public static Color GetValidationColorImpl(this IValidatable self)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return ValidationColors[self.ValidationState];
	}

	static PropSpawnValidation()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
	}
}
