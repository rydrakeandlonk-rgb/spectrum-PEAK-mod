using System;
using UnityEngine;

public class StickyCactus : MonoBehaviour
{
	public bool applyThorn = true;

	private void Start()
	{
		CollisionModifier component = ((Component)this).GetComponent<CollisionModifier>();
		component.onCollide = (Action<Character, CollisionModifier, Collision, Bodypart>)Delegate.Combine(component.onCollide, new Action<Character, CollisionModifier, Collision, Bodypart>(OnCollide));
	}

	private void OnCollide(Character character, CollisionModifier modifier, Collision collision, Bodypart bodypart)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		if (character.IsLocal && RunSettings.GetValue(RunSettings.SETTINGTYPE.Hazard_Thorns) != 0 && !character.warping && !character.data.isInvincible && !character.data.isSkeleton && bodypart.partType != BodypartType.Head && bodypart.partType != BodypartType.Torso && bodypart.partType != BodypartType.Hip && character.TryStickBodypart(bodypart, collision.contacts[0].point, CharacterAfflictions.STATUSTYPE.Thorns, 0f) && applyThorn)
		{
			character.refs.afflictions.AddThorn(collision.contacts[0].point, 0);
		}
	}
}
