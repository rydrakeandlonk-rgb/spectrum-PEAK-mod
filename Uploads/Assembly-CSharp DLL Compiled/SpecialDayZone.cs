using UnityEngine;
using UnityEngine.Serialization;

public class SpecialDayZone : MonoBehaviour
{
	public bool globalZone;

	public bool overrideSun;

	[FormerlySerializedAs("lightIntensity")]
	public float daylLightIntensity = 1.5f;

	public float nightLightIntensity = 1.5f;

	public Color specialSunColor;

	public bool useCustomSun;

	public Light specialLight;

	public bool useCustomColorVals = true;

	public Color specialTopColor;

	public Color specialMidColor;

	public Color specialBottomColor;

	[FormerlySerializedAs("shaderValsToBlend")]
	public ShaderVal[] globalShaderVals;

	private float baseFog;

	public bool overrideFog = true;

	public bool hideLensFlare;

	public float fogDensity = 400f;

	public Bounds bounds;

	public Bounds outerBounds;

	public float blendSize = 50f;

	[Header("Debug")]
	public bool inBounds;

	private void Start()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		bounds.center = ((Component)this).transform.position;
		outerBounds.center = ((Component)this).transform.position;
		outerBounds.size = bounds.size + Vector3.one * blendSize;
		if (Object.op_Implicit((Object)(object)specialLight))
		{
			specialLight.color = Color.black;
		}
		if (Object.op_Implicit((Object)(object)specialLight))
		{
			((Behaviour)specialLight).enabled = false;
		}
	}

	private void OnEnable()
	{
		if (globalZone)
		{
			SpecialDayManager.instance.AddZone(this);
		}
	}

	private void OnDrawGizmosSelected()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		bounds.center = ((Component)this).transform.position;
		outerBounds.center = ((Component)this).transform.position;
		Gizmos.DrawWireCube(bounds.center, bounds.size);
		Gizmos.DrawWireCube(bounds.center, new Vector3(bounds.size.x / 2f, bounds.size.y, bounds.size.z));
		Gizmos.DrawWireCube(bounds.center, new Vector3(bounds.size.x, bounds.size.y / 2f, bounds.size.z));
		Gizmos.DrawWireCube(bounds.center, new Vector3(bounds.size.x, bounds.size.y, bounds.size.z / 2f));
		Gizmos.color = new Color(1f, 1f, 1f, 0.2f);
		outerBounds.size = bounds.size + Vector3.one * blendSize;
		Gizmos.DrawWireCube(outerBounds.center, outerBounds.size);
	}

	private void Update()
	{
		if (!Object.op_Implicit((Object)(object)Character.localCharacter))
		{
			return;
		}
		if (ObservedCharWithinBounds())
		{
			if (Object.op_Implicit((Object)(object)specialLight))
			{
				((Behaviour)specialLight).enabled = true;
			}
			inBounds = true;
		}
		else
		{
			if (Object.op_Implicit((Object)(object)specialLight))
			{
				((Behaviour)specialLight).enabled = false;
			}
			inBounds = false;
		}
	}

	public bool ObservedCharWithinBounds()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (((Component)this).gameObject.activeInHierarchy)
		{
			if (!globalZone)
			{
				return outerBounds.Contains(Character.observedCharacter.Center);
			}
			return true;
		}
		return false;
	}

	private void OnDisable()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)specialLight))
		{
			specialLight.color = Color.black;
			((Behaviour)specialLight).enabled = false;
		}
		for (int i = 0; i < globalShaderVals.Length; i++)
		{
			Shader.SetGlobalFloat(DayNightManager.instance.getShaderValue(globalShaderVals[i].parameter), 0f);
		}
	}
}
