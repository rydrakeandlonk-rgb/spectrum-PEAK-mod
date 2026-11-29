using Unity.Mathematics;
using UnityEngine;
using Zorro.Core.Serizalization;

public class ColorItemData : DataEntryValue
{
	public Color Value;

	public override void SerializeValue(BinarySerializer serializer)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		serializer.WriteFloat4(new float4(Value.r, Value.g, Value.b, Value.a));
	}

	public override void DeserializeValue(BinaryDeserializer deserializer)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		float4 val = deserializer.ReadFloat4();
		Value = new Color(val.x, val.y, val.z, val.w);
	}

	public override string ToString()
	{
		return ((object)Value/*cast due to constrained. prefix*/).ToString();
	}
}
