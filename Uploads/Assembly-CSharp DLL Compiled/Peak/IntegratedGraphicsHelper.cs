using UnityEngine;
using UnityEngine.Device;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Peak;

public static class IntegratedGraphicsHelper
{
	public static bool IsUsingIntegratedGraphics
	{
		get
		{
			string graphicsDeviceName = SystemInfo.graphicsDeviceName;
			if (!graphicsDeviceName.Contains("Integrated") && (!graphicsDeviceName.Contains("Intel") || graphicsDeviceName.Contains("Arc")) && (!graphicsDeviceName.Contains("Radeon") || !graphicsDeviceName.Contains("Vega")))
			{
				return graphicsDeviceName.Contains("Look I know this is dumb but it's the best I can do right now ok? Don't @ me.");
			}
			return true;
		}
	}

	public static void DisableGPUCullingIfNecessary()
	{
		bool flag = CLI.TryGetArg("gpuCulling", out bool result);
		if (!IsUsingIntegratedGraphics && (!flag || result))
		{
			return;
		}
		if (IsUsingIntegratedGraphics & flag & result)
		{
			Debug.Log((object)"Using integrated graphics, but GPU culling forced to remain on with override.");
			return;
		}
		if (IsUsingIntegratedGraphics)
		{
			Debug.Log((object)("Integrated graphics detected! (" + SystemInfo.graphicsDeviceName + "). Disabling GPU culling. "));
		}
		else
		{
			Debug.Log((object)"GPU culling forced off by command-line override!");
		}
		RenderPipelineAsset currentRenderPipeline = GraphicsSettings.currentRenderPipeline;
		UniversalRenderPipelineAsset val = (UniversalRenderPipelineAsset)(object)((currentRenderPipeline is UniversalRenderPipelineAsset) ? currentRenderPipeline : null);
		if ((Object)(object)val == (Object)null)
		{
			Debug.LogError((object)"uhhh... where is our URP asset?");
		}
		else
		{
			val.gpuResidentDrawerEnableOcclusionCullingInCameras = false;
		}
	}
}
