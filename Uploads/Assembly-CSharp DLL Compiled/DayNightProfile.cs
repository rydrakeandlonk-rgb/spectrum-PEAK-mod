using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "DayNightProfile", menuName = "Scriptable Objects/DayNightProfile")]
public class DayNightProfile : ScriptableObject
{
	public float sunIntensity;

	public float moonIntensity;

	public Gradient sunGradient;

	public Gradient skyTopGradient;

	public Gradient skyMidGradient;

	public Gradient skyBottomGradient;

	public Gradient fogGradient;

	public ShaderParameters[] globalShaderFloats;

	public ShaderParameters[] globalStaticShaderFloats;

	[FormerlySerializedAs("globalStaticShaderValues")]
	public ShaderParametersColors[] globalStaticShaderColors;

	public AnimatedShaderParameters[] animatedGlobalShaderFloats;

	private void OnValidate()
	{
	}
}
