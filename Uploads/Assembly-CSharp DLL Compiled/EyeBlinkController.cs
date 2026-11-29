using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class EyeBlinkController : MonoBehaviour
{
	private Character character;

	public UniversalRendererData rend;

	public Material eyeBlinkMaterial;

	public bool enableEyeBlink;

	public AnimationCurve openCurve;

	[Range(0f, 1f)]
	public float eyeOpenValue;

	private ScriptableRendererFeature rendererFeature;

	private void Start()
	{
		RenderPipelineAsset currentRenderPipeline = GraphicsSettings.currentRenderPipeline;
		UniversalRenderPipelineAsset val = (UniversalRenderPipelineAsset)(object)((currentRenderPipeline is UniversalRenderPipelineAsset) ? currentRenderPipeline : null);
		ScriptableRendererData obj = val.rendererDataList[0];
		rend = (UniversalRendererData)(object)((obj is UniversalRendererData) ? obj : null);
		character = ((Component)this).GetComponentInParent<Character>();
		if (!character.IsLocal)
		{
			((Behaviour)this).enabled = false;
			return;
		}
		foreach (ScriptableRendererFeature rendererFeature in ((ScriptableRendererData)rend).rendererFeatures)
		{
			if (((Object)rendererFeature).name == "Eye Blink")
			{
				this.rendererFeature = rendererFeature;
			}
		}
		this.rendererFeature.SetActive(true);
		setEyeBlinkActive();
	}

	private void setEyeBlinkActive()
	{
		if (character.IsLocal)
		{
			eyeBlinkMaterial.SetFloat("_EyeOpen", (float)(enableEyeBlink ? 1 : 0));
			if (!enableEyeBlink)
			{
				rendererFeature.SetActive(false);
				eyeBlinkMaterial.SetFloat("_EyeOpen", 1f);
			}
		}
	}

	private void Update()
	{
		if (!character.IsLocal)
		{
			return;
		}
		if (character.data.passedOutOnTheBeach > 0f)
		{
			eyeOpenValue = 0f;
			enableEyeBlink = true;
		}
		else
		{
			eyeOpenValue = Mathf.MoveTowards(eyeOpenValue, 1f, Time.deltaTime * 0.15f);
			if (eyeOpenValue >= 0.999f)
			{
				enableEyeBlink = false;
				rendererFeature.SetActive(false);
			}
			else
			{
				enableEyeBlink = true;
			}
		}
		if (enableEyeBlink)
		{
			rendererFeature.SetActive(true);
			eyeBlinkMaterial.SetFloat("_EyeOpen", Mathf.Clamp01(openCurve.Evaluate(eyeOpenValue)));
		}
	}

	private void OnDisable()
	{
		if ((Object)(object)rendererFeature != (Object)null)
		{
			rendererFeature.SetActive(false);
		}
		eyeBlinkMaterial.SetFloat("_EyeOpen", 1f);
	}
}
