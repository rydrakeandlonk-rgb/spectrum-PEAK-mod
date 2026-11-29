using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[Serializable]
public class GodCam
{
	public float lookSens = 5f;

	public float lookDrag = 3f;

	public float force = 5f;

	public float drag = 3f;

	[SerializeField]
	private float initialFocusDistance = 10f;

	[SerializeField]
	private float initialFocalLength = 50f;

	[SerializeField]
	private float focusScalar = 1f;

	private Vector3 vel = Vector3.zero;

	private Vector2 lookData = Vector2.zero;

	private Vector2 lookVel = Vector2.zero;

	private bool isOrbiting;

	private Vector3 orbitingPoint;

	private Character orbitingCharacter;

	private float currentKeyMult = 1f;

	private float currentKeyMultTarget = 1f;

	private float sprintMult = 1f;

	private float targetFov = 70f;

	private float targetFocusDistance;

	private float targetFocalLength;

	private bool _init;

	private DepthOfField _dof;

	private float orbitinAmount;

	internal bool canOrbit = true;

	public void Update(Transform transform, MainCamera cam)
	{
		if (!_init)
		{
			Reset();
		}
		((VolumeComponent)_dof).active = true;
		DoOrbiting(transform, cam);
		DoRotation(transform, cam);
		DoMovement(transform, cam);
		DoFOV(transform, cam);
		DoDoF();
		DoGamefeel(transform, cam);
	}

	public void Reset()
	{
		if (!_init)
		{
			GUIManager.instance.blurVolume.profile.TryGet<DepthOfField>(ref _dof);
			_init = true;
		}
		((VolumeComponent)_dof).active = false;
		targetFocalLength = initialFocalLength;
		targetFocusDistance = initialFocusDistance;
	}

	private void DoOrbiting(Transform transform, MainCamera cam)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		if (!isOrbiting)
		{
			if (Input.GetKey((KeyCode)323) && canOrbit)
			{
				Character orbitCharacter = GetOrbitCharacter(transform, cam);
				if (Object.op_Implicit((Object)(object)orbitCharacter))
				{
					isOrbiting = true;
					orbitingCharacter = orbitCharacter;
					orbitingPoint = orbitCharacter.Center;
				}
				else
				{
					RaycastHit val = HelperFunctions.LineCheck(transform.position, transform.TransformPoint(Vector3.forward * 5000f), HelperFunctions.LayerType.AllPhysical, 0f, (QueryTriggerInteraction)1);
					if (Object.op_Implicit((Object)(object)val.transform))
					{
						isOrbiting = true;
						orbitingCharacter = null;
						orbitingPoint = val.point;
					}
				}
			}
		}
		else if (!Input.GetKey((KeyCode)323))
		{
			isOrbiting = false;
		}
		if (isOrbiting)
		{
			orbitinAmount = Mathf.MoveTowards(orbitinAmount, 1f, Time.unscaledDeltaTime * Mathf.Lerp(orbitinAmount, 1f, 0.3f));
		}
		else
		{
			orbitinAmount = Mathf.Lerp(orbitinAmount, 0f, Time.unscaledDeltaTime * 2f);
		}
		if (orbitinAmount > 0.001f)
		{
			if (Object.op_Implicit((Object)(object)orbitingCharacter))
			{
				orbitingPoint = orbitingCharacter.Center;
			}
			Vector3 val2 = orbitingPoint - transform.position;
			Vector3 normalized = val2.normalized;
			Vector3 dir = FRILerp.Lerp(transform.forward, normalized, 2f * orbitinAmount, useTimeScale: false);
			lookVel = Vector2.op_Implicit(FRILerp.Lerp(Vector2.op_Implicit(lookVel), Vector2.op_Implicit(Vector2.zero), 2f * orbitinAmount, useTimeScale: false));
			lookData = Vector2.op_Implicit(HelperFunctions.DirectionToLook(dir));
		}
	}

	private Character GetOrbitCharacter(Transform transform, MainCamera cam)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		float num = 15f;
		Character result = null;
		foreach (Character allCharacter in Character.AllCharacters)
		{
			float num2 = Vector3.Angle(allCharacter.Center - transform.position, transform.forward);
			if (num2 < num)
			{
				RaycastHit val = HelperFunctions.LineCheck(transform.position, allCharacter.Center, HelperFunctions.LayerType.TerrainMap, 0f, (QueryTriggerInteraction)1);
				if ((Object)(object)val.transform == (Object)null)
				{
					num = num2;
					result = allCharacter;
				}
			}
		}
		return result;
	}

	private void DoGamefeel(Transform transform, MainCamera cam)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		transform.Rotate(GamefeelHandler.instance.GetRotation(), (Space)0);
	}

	private void DoFOV(Transform transform, MainCamera cam)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		float num = cam.cam.fieldOfView / 70f;
		targetFov += (0f - Input.mouseScrollDelta.y) * 2f * Mathf.Lerp(num, 1f, 0.25f);
		targetFov = Mathf.Clamp(targetFov, 1f, 120f);
		cam.cam.fieldOfView = Mathf.Lerp(cam.cam.fieldOfView, targetFov, Time.unscaledDeltaTime * 5f);
	}

	private void DoDoF()
	{
		if (Input.GetMouseButton(0))
		{
			targetFocusDistance += focusScalar * sprintMult * Input.GetAxis("Mouse Y");
		}
		if (Input.GetMouseButton(1))
		{
			targetFocalLength += focusScalar * sprintMult * (0f - Input.GetAxis("Mouse X"));
		}
		((VolumeParameter<float>)(object)_dof.focalLength).value = targetFocalLength;
		((VolumeParameter<float>)(object)_dof.focusDistance).value = targetFocusDistance;
	}

	private void DoMovement(Transform transform, MainCamera cam)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		currentKeyMult = Mathf.Lerp(currentKeyMult, currentKeyMultTarget, Time.unscaledDeltaTime * 2f);
		if (Input.GetKey((KeyCode)304))
		{
			sprintMult = Mathf.Lerp(sprintMult, 10f, Time.unscaledDeltaTime * 2f);
		}
		else
		{
			sprintMult = Mathf.Lerp(sprintMult, 1f, Time.unscaledDeltaTime * 2f);
		}
		Vector3 zero = Vector3.zero;
		if (Input.GetKey((KeyCode)119))
		{
			zero.z++;
		}
		if (Input.GetKey((KeyCode)115))
		{
			zero.z--;
		}
		if (Input.GetKey((KeyCode)97))
		{
			zero.x--;
		}
		if (Input.GetKey((KeyCode)100))
		{
			zero.x++;
		}
		if (Input.GetKey((KeyCode)32) || Input.GetKey((KeyCode)101))
		{
			zero.y++;
		}
		if (Input.GetKey((KeyCode)306) || Input.GetKey((KeyCode)113))
		{
			zero.y--;
		}
		vel += transform.TransformDirection(new Vector3(zero.x, zero.y, zero.z)) * force * sprintMult * currentKeyMult * Time.unscaledDeltaTime;
		vel = FRILerp.Lerp(vel, Vector3.zero, drag, useTimeScale: false);
		transform.position += vel * Time.unscaledDeltaTime;
	}

	private void DoRotation(Transform transform, MainCamera cam)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		float num = cam.cam.fieldOfView / 70f;
		Vector2 val = (Vector2)((Input.GetMouseButton(0) || Input.GetMouseButton(1)) ? Vector2.zero : new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")));
		lookVel += val * 0.1f * lookSens * num;
		lookVel = Vector2.op_Implicit(FRILerp.Lerp(Vector2.op_Implicit(lookVel), Vector2.op_Implicit(Vector2.zero), lookDrag, useTimeScale: false));
		lookData += lookVel * Time.unscaledDeltaTime;
		transform.rotation = Quaternion.LookRotation(HelperFunctions.LookToDirection(new Vector3(lookData.x, lookData.y, 0f), Vector3.forward));
	}

	public GodCam()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
	}
}
