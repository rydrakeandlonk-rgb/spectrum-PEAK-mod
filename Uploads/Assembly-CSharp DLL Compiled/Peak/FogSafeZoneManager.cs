using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Peak;

public class FogSafeZoneManager : LevelGenStep
{
	public static FogSafeZoneManager instance;

	private static readonly int ID_SAFEZONE = Shader.PropertyToID("FogSafeZone");

	private static readonly int ID_SAFEZONEPOS = Shader.PropertyToID("SafeZonePosition");

	private static readonly int ID_GLOOMVISOFFSET = Shader.PropertyToID("GloomVisibiltyOffset");

	public Transform fogSafeZones;

	public List<GloomSafeZone> fogSafeZonesArray = new List<GloomSafeZone>();

	private float distance;

	private float fogBlend;

	public GloomSafeZone closestZone;

	private float lerpedFogBlend = 1f;

	private float lerpedVisOffset;

	private void Awake()
	{
		instance = this;
	}

	public void GetSafeZones()
	{
		fogSafeZonesArray.AddRange(((Component)fogSafeZones).GetComponentsInChildren<GloomSafeZone>());
	}

	private void Update()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (Character.localCharacterExists)
		{
			if (!GloomSafeZone.TryGetClosestSafeZone(Character.localCharacter.Center, out closestZone, out distance, forSafety: false))
			{
				fogBlend = 0f;
			}
			else
			{
				fogBlend = (distance - closestZone.visualRadius) / closestZone.falloff;
				fogBlend = Mathf.Clamp01(fogBlend);
				Shader.SetGlobalVector(ID_SAFEZONEPOS, Vector4.op_Implicit(((Component)closestZone).transform.position));
			}
			lerpedFogBlend = Mathf.Lerp(lerpedFogBlend, fogBlend, Time.deltaTime);
			Shader.SetGlobalFloat(ID_SAFEZONE, 1f - lerpedFogBlend);
			float zoneVisibility = GloomSafeZone.GetZoneVisibility();
			lerpedVisOffset = Mathf.Lerp(lerpedVisOffset, zoneVisibility, Time.deltaTime * 4f);
			Shader.SetGlobalFloat(ID_GLOOMVISOFFSET, lerpedVisOffset);
		}
	}

	public override void ExecuteImmediately()
	{
		GetSafeZones();
	}

	public override IEnumerator Execute()
	{
		GetSafeZones();
		yield break;
	}

	public override void Clear()
	{
		fogSafeZonesArray.Clear();
	}
}
