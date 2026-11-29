using UnityEngine;
using UnityEngine.InputSystem;

namespace Peak.Math;

internal static class InputProcessorHelpers
{
	[RuntimeInitializeOnLoadMethod]
	private static void Initialize()
	{
		InputSystem.RegisterProcessor<FramerateIndependentProcessor>((string)null);
		InputSystem.RegisterProcessor<Clamp01Processor>((string)null);
	}
}
