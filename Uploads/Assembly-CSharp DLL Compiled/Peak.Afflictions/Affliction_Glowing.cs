using System;
using UnityEngine;
using Zorro.Core.Serizalization;

namespace Peak.Afflictions;

[Serializable]
public class Affliction_Glowing : Affliction
{
	public GameObject pointLightPref;

	private GameObject pointLightInstance;

	public override AfflictionType GetAfflictionType()
	{
		return AfflictionType.Glowing;
	}

	public override void OnApplied()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		base.OnApplied();
		Material obj = ((Renderer)character.refs.mainRenderer).materials[0];
		float num = obj.GetFloat("_Glow");
		obj.SetFloat("_Glow", num + 1f);
		pointLightInstance = Object.Instantiate<GameObject>(pointLightPref, character.GetBodypart(BodypartType.Head).transform);
		pointLightInstance.transform.localPosition = Vector3.zero;
	}

	public override void OnRemoved()
	{
		base.OnRemoved();
		Material obj = ((Renderer)character.refs.mainRenderer).materials[0];
		float num = obj.GetFloat("_Glow");
		obj.SetFloat("_Glow", num - 1f);
		Object.DestroyImmediate((Object)(object)pointLightInstance);
	}

	public override void Stack(Affliction incomingAffliction)
	{
		totalTime = Mathf.Max(totalTime, incomingAffliction.totalTime);
	}

	public override void Serialize(BinarySerializer serializer)
	{
		serializer.WriteFloat(totalTime);
	}

	public override void Deserialize(BinaryDeserializer serializer)
	{
		totalTime = serializer.ReadFloat();
	}
}
