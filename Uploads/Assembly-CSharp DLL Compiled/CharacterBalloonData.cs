using System;
using UnityEngine;
using Zorro.Core.Serizalization;

public class CharacterBalloonData : IBinarySerializable
{
	public Color color;

	public void Serialize(BinarySerializer serializer)
	{
		throw new NotImplementedException();
	}

	public void Deserialize(BinaryDeserializer deserializer)
	{
		throw new NotImplementedException();
	}
}
