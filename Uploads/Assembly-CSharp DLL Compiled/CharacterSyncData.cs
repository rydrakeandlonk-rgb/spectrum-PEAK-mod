using System;
using Unity.Mathematics;
using UnityEngine;
using Zorro.Core;
using Zorro.Core.Serizalization;

public struct CharacterSyncData : IBinarySerializable
{
	[Flags]
	public enum Flags : byte
	{
		NONE = 0,
		SPRINT = 1,
		ROPE_CLIMBING = 2,
		WALK_RIGHT = 4,
		WALK_LEFT = 8,
		WALK_FORWARD = 0x10,
		WALK_BACKWARD = 0x20,
		CLIMBING = 0x40,
		IS_GROUNDED = 0x80
	}

	public float3 hipLocation;

	public float2 lookValues;

	public Vector2 movementInput;

	public bool isSprinting;

	public float sinceGrounded;

	public bool ropeClimbing;

	public float ropePercent;

	public float3 averageVelocity;

	public bool isClimbing;

	public bool isGrounded;

	public float3 groundNormal;

	public float3 groundPos;

	public float3 climbPos;

	public float stammina;

	public float extraStammina;

	public int petrify;

	public float spectateZoom;

	public float isChargingThrow;

	public void Serialize(BinarySerializer serializer)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		serializer.WriteFloat3(hipLocation);
		serializer.WriteHalf2(new half2((half)lookValues.x, (half)lookValues.y));
		Flags flags = Flags.NONE;
		if (isSprinting)
		{
			flags |= Flags.SPRINT;
		}
		if (movementInput.x > 0.01f)
		{
			flags |= Flags.WALK_RIGHT;
		}
		if (movementInput.x < -0.01f)
		{
			flags |= Flags.WALK_LEFT;
		}
		if (movementInput.y > 0.01f)
		{
			flags |= Flags.WALK_FORWARD;
		}
		if (movementInput.y < -0.01f)
		{
			flags |= Flags.WALK_BACKWARD;
		}
		if (ropeClimbing)
		{
			flags |= Flags.ROPE_CLIMBING;
		}
		if (isClimbing)
		{
			flags |= Flags.CLIMBING;
		}
		if (isGrounded)
		{
			flags |= Flags.IS_GROUNDED;
		}
		serializer.WriteByte((byte)flags);
		serializer.WriteHalf((half)sinceGrounded);
		if (ropeClimbing)
		{
			serializer.WriteHalf((half)ropePercent);
		}
		serializer.WriteHalf3((half3)averageVelocity);
		serializer.WriteHalf3((half3)groundNormal);
		serializer.WriteHalf3((half3)groundPos);
		if (isClimbing)
		{
			serializer.WriteHalf3((half3)climbPos);
		}
		serializer.WriteHalf((half)stammina);
		serializer.WriteHalf((half)extraStammina);
		serializer.WriteHalf((half)spectateZoom);
		serializer.WriteHalf((half)isChargingThrow);
		serializer.WriteInt(petrify);
	}

	public void Deserialize(BinaryDeserializer deserializer)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		hipLocation = deserializer.ReadFloat3();
		lookValues = float2.op_Implicit(new Vector2(half.op_Implicit(deserializer.ReadHalf()), half.op_Implicit(deserializer.ReadHalf())));
		Flags flags = (Flags)deserializer.ReadByte();
		Vector2 zero = Vector2.zero;
		isSprinting = EnumFlagExtensions.HasFlagUnsafe<Flags>(flags, Flags.SPRINT);
		if (EnumFlagExtensions.HasFlagUnsafe<Flags>(flags, Flags.WALK_RIGHT))
		{
			zero.x++;
		}
		if (EnumFlagExtensions.HasFlagUnsafe<Flags>(flags, Flags.WALK_LEFT))
		{
			zero.x--;
		}
		if (EnumFlagExtensions.HasFlagUnsafe<Flags>(flags, Flags.WALK_FORWARD))
		{
			zero.y++;
		}
		if (EnumFlagExtensions.HasFlagUnsafe<Flags>(flags, Flags.WALK_BACKWARD))
		{
			zero.y--;
		}
		movementInput = zero;
		sinceGrounded = half.op_Implicit(deserializer.ReadHalf());
		ropeClimbing = EnumFlagExtensions.HasFlagUnsafe<Flags>(flags, Flags.ROPE_CLIMBING);
		if (ropeClimbing)
		{
			ropePercent = half.op_Implicit(deserializer.ReadHalf());
		}
		averageVelocity = float3.op_Implicit(deserializer.ReadHalf3());
		isClimbing = EnumFlagExtensions.HasFlagUnsafe<Flags>(flags, Flags.CLIMBING);
		isGrounded = EnumFlagExtensions.HasFlagUnsafe<Flags>(flags, Flags.IS_GROUNDED);
		groundNormal = float3.op_Implicit(deserializer.ReadHalf3());
		groundPos = float3.op_Implicit(deserializer.ReadHalf3());
		if (isClimbing)
		{
			climbPos = float3.op_Implicit(deserializer.ReadHalf3());
		}
		stammina = half.op_Implicit(deserializer.ReadHalf());
		extraStammina = half.op_Implicit(deserializer.ReadHalf());
		spectateZoom = half.op_Implicit(deserializer.ReadHalf());
		isChargingThrow = half.op_Implicit(deserializer.ReadHalf());
		petrify = deserializer.ReadInt();
	}
}
