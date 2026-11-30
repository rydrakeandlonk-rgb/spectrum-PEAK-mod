using System;
using UnityEngine;

public class SandStoneClimb : MonoBehaviour
{
	private void Start()
	{
		ClimbModifierSurface component = ((Component)this).GetComponent<ClimbModifierSurface>();
		component.onClimbAction = (Action<Character>)Delegate.Combine(component.onClimbAction, new Action<Character>(OnClimb));
		CollisionModifier component2 = ((Component)this).GetComponent<CollisionModifier>();
		component2.onCollide = (Action<Character, CollisionModifier, Collision, Bodypart>)Delegate.Combine(component2.onCollide, new Action<Character, CollisionModifier, Collision, Bodypart>(OnCollide));
	}

	private void OnCollide(Character character, CollisionModifier modifier, Collision collision, Bodypart bodypart)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).transform.localScale = Vector3.MoveTowards(((Component)this).transform.localScale, Vector3.zero, Time.deltaTime * 0.05f);
	}

	private void OnClimb(Character character)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).transform.localScale = Vector3.MoveTowards(((Component)this).transform.localScale, Vector3.zero, Time.deltaTime * 0.1f);
	}
}
