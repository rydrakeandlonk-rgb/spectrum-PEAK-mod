using UnityEngine;
using Zorro.Core.Serizalization;

namespace Peak.Afflictions;

public class Affliction_RadiateInfiniteStam : Affliction
{
	public float radius;

	private float refreshTick;

	public override AfflictionType GetAfflictionType()
	{
		return AfflictionType.RadiateInfiniteStam;
	}

	internal override void UpdateEffectNetworked()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		refreshTick -= Time.deltaTime;
		if (refreshTick <= 0f)
		{
			refreshTick += 0.5f;
			if (Vector3.Distance(Character.localCharacter.Center, character.Center) <= radius)
			{
				Character.localCharacter.refs.afflictions.AddAffliction(new Affliction_InfiniteStamina(1f));
			}
		}
	}

	public override void OnApplied()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		Object.Instantiate<InfiniteStamSphere>(character.refs.infiniteStamSphere, ((Component)character.GetBodypartRig(BodypartType.Hip)).transform.position, Quaternion.identity).Initialize(character, radius, totalTime);
	}

	public override void Stack(Affliction incomingAffliction)
	{
		totalTime = incomingAffliction.totalTime;
		timeElapsed = 0f;
	}

	public override void Serialize(BinarySerializer serializer)
	{
		serializer.WriteFloat(totalTime);
		serializer.WriteFloat(radius);
	}

	public override void Deserialize(BinaryDeserializer serializer)
	{
		totalTime = serializer.ReadFloat();
		radius = serializer.ReadFloat();
	}
}
