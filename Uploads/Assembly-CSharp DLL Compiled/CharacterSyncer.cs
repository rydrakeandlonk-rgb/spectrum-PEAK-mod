using System.Runtime.CompilerServices;
using Photon.Pun;
using Unity.Mathematics;
using UnityEngine;
using Zorro.Core;
using Zorro.Core.CLI;

[DefaultExecutionOrder(-100)]
public class CharacterSyncer : PhotonBinaryStreamSerializer<CharacterSyncData>
{
	private Character m_character;

	private Optionable<float3> lastPosition;

	private Optionable<float3> lastPreWarpPosition;

	private bool wasWarping;

	private Optionable<float2> lastLook;

	private float sinceLastPackageUpdate;

	public Vector3 LastPosition
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return float3.op_Implicit(lastPosition.Value);
		}
	}

	public Vector3 tPos
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		m_character = ((Component)this).GetComponent<Character>();
	}

	public override CharacterSyncData GetDataToWrite()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		return new CharacterSyncData
		{
			hipLocation = float3.op_Implicit(m_character.GetBodypart(BodypartType.Hip).Rig.position),
			lookValues = float2.op_Implicit(m_character.data.lookValues),
			movementInput = m_character.input.movementInput,
			isSprinting = m_character.data.isSprinting,
			sinceGrounded = m_character.data.sinceGrounded,
			ropePercent = m_character.data.ropePercent,
			ropeClimbing = m_character.data.isRopeClimbing,
			averageVelocity = float3.op_Implicit(GetAverageVelocity()),
			isClimbing = m_character.data.isClimbing,
			isGrounded = m_character.data.isGrounded,
			climbPos = float3.op_Implicit(m_character.data.climbPos),
			groundNormal = float3.op_Implicit(m_character.data.groundNormal),
			groundPos = float3.op_Implicit(m_character.data.groundPos),
			stammina = m_character.data.currentStamina,
			extraStammina = m_character.data.extraStamina,
			spectateZoom = m_character.data.spectateZoom,
			isChargingThrow = (m_character.refs.items.isChargingThrow ? 1 : 0),
			petrify = m_character.data.petrifyAmount
		};
	}

	public Vector3 GetAverageVelocity()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (m_character.warping)
		{
			return Vector3.zero;
		}
		return m_character.data.avarageVelocity;
	}

	private float ComputeScalar(float incoming, float current)
	{
		if (Mathf.Abs(incoming) >= Mathf.Abs(current))
		{
			return 1f;
		}
		return incoming / current;
	}

	private float ComputeDelta(float incoming, float current)
	{
		if (Mathf.Abs(incoming) < Mathf.Abs(current))
		{
			return 0f;
		}
		return incoming - current;
	}

	public override void OnDataReceived(CharacterSyncData data)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		sinceLastPackageUpdate = 0f;
		base.OnDataReceived(data);
		if (m_character.warping && !wasWarping)
		{
			lastPreWarpPosition = lastPosition;
		}
		wasWarping = m_character.warping;
		lastLook = Optionable<float2>.Some(float2.op_Implicit(m_character.data.lookValues));
		lastPosition = Optionable<float3>.Some(m_character.warping ? RemoteValue.Value.hipLocation : float3.op_Implicit(m_character.GetBodypart(BodypartType.Hip).Rig.position));
		Vector3 averageVelocity = GetAverageVelocity();
		Vector3 val = float3.op_Implicit(data.averageVelocity);
		Vector3 val2 = new Vector3(ComputeScalar(val.x, averageVelocity.x), ComputeScalar(val.y, averageVelocity.y), ComputeScalar(val.z, averageVelocity.z));
		Vector3 val3 = new Vector3(ComputeDelta(val.x, averageVelocity.x), ComputeDelta(val.y, averageVelocity.y), ComputeDelta(val.z, averageVelocity.z));
		foreach (Bodypart part in m_character.refs.ragdoll.partList)
		{
			if (!part.Rig.isKinematic && !m_character.warping)
			{
				part.Rig.linearVelocity = Vector3.Scale(part.Rig.linearVelocity, val2) + val3;
			}
		}
		m_character.input.movementInput = data.movementInput;
		m_character.data.isSprinting = data.isSprinting;
		if (Mathf.Abs(m_character.data.sinceGrounded - data.sinceGrounded) > 2f)
		{
			m_character.data.sinceGrounded = data.sinceGrounded;
		}
		if (data.ropeClimbing)
		{
			m_character.data.ropePercent = data.ropePercent;
		}
		m_character.data.avarageLastFrameVelocity = m_character.data.avarageVelocity;
		m_character.data.avarageVelocity = val;
		m_character.data.groundNormal = float3.op_Implicit(data.groundNormal);
		m_character.data.groundPos = float3.op_Implicit(data.groundPos);
		if (data.isClimbing)
		{
			m_character.data.climbPos = float3.op_Implicit(data.climbPos);
		}
		m_character.data.isGrounded = data.isGrounded;
		m_character.data.currentStamina = data.stammina;
		m_character.data.extraStamina = data.extraStammina;
		m_character.data.spectateZoom = data.spectateZoom;
		m_character.refs.items.isChargingThrow = data.isChargingThrow > 0.5f;
		m_character.data.SetPetrify(data.petrify);
	}

	private void Update()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		if (!photonView.IsMine && !RemoteValue.IsNone && !lastLook.IsNone)
		{
			double num = 1f / (float)PhotonNetwork.SerializationRate;
			sinceLastPackageUpdate += Time.deltaTime;
			float num2 = (float)((double)sinceLastPackageUpdate / num);
			Vector2 val = float2.op_Implicit(RemoteValue.Value.lookValues);
			Vector2 lookValues = Vector2.Lerp(float2.op_Implicit(lastLook.Value), val, num2);
			m_character.data.lookValues = lookValues;
		}
	}

	private void FixedUpdate()
	{
		if (!photonView.IsMine && !RemoteValue.IsNone && !lastPosition.IsNone && !Object.op_Implicit((Object)(object)m_character.data.carrier))
		{
			InterpolateRigPositions();
		}
	}

	private void OnDrawGizmos()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		if (!RemoteValue.IsNone)
		{
			Gizmos.color = Color.green;
			Gizmos.DrawSphere(float3.op_Implicit(RemoteValue.Value.hipLocation), 0.2f);
			float num = Mathf.Clamp01(Vector3.Distance(tPos, LastPosition) / Vector3.Distance(LastPosition, float3.op_Implicit(RemoteValue.Value.hipLocation)));
			Gizmos.color = Color.Lerp(Color.red, Color.green, num);
			Gizmos.DrawLine(LastPosition, tPos);
			Gizmos.DrawCube(tPos, 0.1f * Vector3.one);
		}
	}

	private void InterpolateRigPositions()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		if (!m_character.warping)
		{
			Vector3 val = float3.op_Implicit(RemoteValue.Value.hipLocation);
			tPos = Vector3.Lerp(float3.op_Implicit(lastPosition.Value), val, 0.3f);
			Vector3 position = m_character.GetBodypart(BodypartType.Hip).Rig.position;
			Vector3 val2 = tPos - position;
			if (val2.sqrMagnitude > 100f)
			{
				m_character.refs.ragdoll.MoveAllRigsInDirection(val2);
				m_character.refs.ragdoll.HaltBodyVelocity();
				return;
			}
			val2.y *= 0f;
			float num = tPos.y - position.y;
			float num2 = Mathf.Abs(num);
			float num3 = Mathf.InverseLerp(0.3f, 0.6f, num2) * Mathf.Sign(num);
			val2 += Vector3.up * num3;
			m_character.refs.ragdoll.MoveAllRigsInDirection(val2 * 0.1f);
		}
	}

	[ConsoleCommand]
	public static void SnapToRemoteValues()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		CharacterSyncer[] array = Object.FindObjectsByType<CharacterSyncer>((FindObjectsInactive)1, (FindObjectsSortMode)0);
		foreach (CharacterSyncer characterSyncer in array)
		{
			if (!characterSyncer.m_character.IsLocal)
			{
				characterSyncer.lastPosition = (characterSyncer.RemoteValue.IsSome ? Optionable<float3>.Some(characterSyncer.RemoteValue.Value.hipLocation) : Optionable<float3>.None);
			}
		}
	}

	public void BreakIt()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		lastPosition = lastPreWarpPosition;
	}
}
