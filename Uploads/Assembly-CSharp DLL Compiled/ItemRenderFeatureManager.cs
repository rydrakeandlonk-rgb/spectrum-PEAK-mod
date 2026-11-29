using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Serialization;

public class ItemRenderFeatureManager : MonoBehaviour
{
	private ScriptableRendererFeature rendererFeature;

	[FormerlySerializedAs("falseOnStart")]
	public bool disabledOnStart;

	public UniversalRendererData rend;

	public string featureName;

	private void Start()
	{
		RenderPipelineAsset currentRenderPipeline = GraphicsSettings.currentRenderPipeline;
		UniversalRenderPipelineAsset val = (UniversalRenderPipelineAsset)(object)((currentRenderPipeline is UniversalRenderPipelineAsset) ? currentRenderPipeline : null);
		if ((Object)(object)val != (Object)null)
		{
			ScriptableRendererData obj = val.rendererDataList[0];
			rend = (UniversalRendererData)(object)((obj is UniversalRendererData) ? obj : null);
		}
		getRendererFeature();
		if (disabledOnStart)
		{
			setFeatureActive(active: false);
		}
	}

	private void getRendererFeature()
	{
		foreach (ScriptableRendererFeature rendererFeature in ((ScriptableRendererData)rend).rendererFeatures)
		{
			if (((Object)rendererFeature).name == featureName)
			{
				this.rendererFeature = rendererFeature;
			}
		}
	}

	public void setFeatureActive(bool active)
	{
		rendererFeature.SetActive(active);
		MonoBehaviour.print((object)active);
		_ = (Object)(object)rendererFeature != (Object)null;
	}

	private void OnDisable()
	{
		setFeatureActive(active: false);
	}
}
