using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class SingleBufferFeature : ScriptableRendererFeature
{
	public class CustomRenderPass : ScriptableRenderPass
	{
		private Settings settings;

		private FilteringSettings filteringSettings;

		private ProfilingSampler _profilingSampler;

		private List<ShaderTagId> shaderTagsList = new List<ShaderTagId>();

		private RTHandle rtCustomColor;

		private RTHandle rtTempColor;

		public CustomRenderPass(Settings settings, string name)
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Expected Obj, but got Unknown
			this.settings = settings;
			filteringSettings = new FilteringSettings((Nullable)RenderQueueRange.transparent, LayerMask.op_Implicit(settings.layerMask), uint.MaxValue, 0);
			shaderTagsList.Add(new ShaderTagId("SRPDefaultUnlit"));
			shaderTagsList.Add(new ShaderTagId("UniversalForward"));
			shaderTagsList.Add(new ShaderTagId("UniversalForwardOnly"));
			_profilingSampler = new ProfilingSampler(name);
		}

		public override void OnCameraSetup(CommandBuffer cmd, ref RenderingData renderingData)
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
			cameraTargetDescriptor.depthBufferBits = 0;
			RenderingUtils.ReAllocateIfNeeded(ref rtTempColor, ref cameraTargetDescriptor, (FilterMode)0, (TextureWrapMode)0, false, 1, 0f, "_TemporaryColorTexture");
			if (settings.colorTargetDestinationID != "")
			{
				RenderingUtils.ReAllocateIfNeeded(ref rtCustomColor, ref cameraTargetDescriptor, (FilterMode)0, (TextureWrapMode)0, false, 1, 0f, settings.colorTargetDestinationID);
			}
			else
			{
				rtCustomColor = renderingData.cameraData.renderer.cameraColorTargetHandle;
			}
			RTHandle cameraDepthTargetHandle = renderingData.cameraData.renderer.cameraDepthTargetHandle;
			((ScriptableRenderPass)this).ConfigureTarget(rtCustomColor, cameraDepthTargetHandle);
			((ScriptableRenderPass)this).ConfigureClear((ClearFlag)1, new Color(0f, 0f, 0f, 0f));
		}

		public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			CommandBuffer val = CommandBufferPool.Get();
			ProfilingScope val2 = new ProfilingScope(val, _profilingSampler);
			try
			{
				context.ExecuteCommandBuffer(val);
				val.Clear();
				SortingCriteria val3 = (SortingCriteria)23;
				DrawingSettings val4 = ((ScriptableRenderPass)this).CreateDrawingSettings(shaderTagsList, ref renderingData, val3);
				if ((Object)(object)settings.overrideMaterial != (Object)null)
				{
					val4.overrideMaterialPassIndex = settings.overrideMaterialPass;
					val4.overrideMaterial = settings.overrideMaterial;
				}
				context.DrawRenderers(renderingData.cullResults, ref val4, ref filteringSettings);
				if (settings.colorTargetDestinationID != "")
				{
					val.SetGlobalTexture(settings.colorTargetDestinationID, RTHandle.op_Implicit(rtCustomColor));
				}
				if ((Object)(object)settings.blitMaterial != (Object)null)
				{
					RTHandle cameraColorTargetHandle = renderingData.cameraData.renderer.cameraColorTargetHandle;
					if (cameraColorTargetHandle != null && rtTempColor != null)
					{
						Blitter.BlitCameraTexture(val, cameraColorTargetHandle, rtTempColor, settings.blitMaterial, 0);
						Blitter.BlitCameraTexture(val, rtTempColor, cameraColorTargetHandle, 0f, false);
					}
				}
			}
			finally
			{
				((IDisposable)val2/*cast due to constrained. prefix*/).Dispose();
			}
			context.ExecuteCommandBuffer(val);
			val.Clear();
			CommandBufferPool.Release(val);
		}

		public override void OnCameraCleanup(CommandBuffer cmd)
		{
		}

		public void Dispose()
		{
			if (settings.colorTargetDestinationID != "")
			{
				RTHandle val = rtCustomColor;
				if (val != null)
				{
					val.Release();
				}
			}
			RTHandle val2 = rtTempColor;
			if (val2 != null)
			{
				val2.Release();
			}
		}
	}

	[Serializable]
	public class Settings
	{
		public bool showInSceneView = true;

		public RenderPassEvent _event = (RenderPassEvent)300;

		[Header("Draw Renderers Settings")]
		public LayerMask layerMask = LayerMask.op_Implicit(1);

		public Material overrideMaterial;

		public int overrideMaterialPass;

		public string colorTargetDestinationID = "";

		[Header("Blit Settings")]
		public Material blitMaterial;

		public Settings()
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		}
	}

	public Settings settings = new Settings();

	private CustomRenderPass m_ScriptablePass;

	public override void Create()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		m_ScriptablePass = new CustomRenderPass(settings, ((Object)this).name);
		((ScriptableRenderPass)m_ScriptablePass).renderPassEvent = settings._event;
	}

	public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		CameraType val = renderingData.cameraData.cameraType;
		if ((int)val != 4 && (settings.showInSceneView || (int)val != 2))
		{
			renderer.EnqueuePass((ScriptableRenderPass)(object)m_ScriptablePass);
		}
	}

	protected override void Dispose(bool disposing)
	{
		m_ScriptablePass.Dispose();
	}
}
