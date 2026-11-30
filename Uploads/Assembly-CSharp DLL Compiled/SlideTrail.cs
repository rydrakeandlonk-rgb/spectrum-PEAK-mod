using UnityEngine;

public class SlideTrail : MonoBehaviour
{
	private ParticleSystem l;

	private ParticleSystem r;

	private Character character;

	private void Start()
	{
		ParticleSystem[] componentsInChildren = ((Component)this).GetComponentsInChildren<ParticleSystem>();
		l = componentsInChildren[0];
		r = componentsInChildren[1];
		character = ((Component)this).GetComponentInParent<Character>();
	}

	private void Update()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		((Component)l).transform.position = character.GetBodypartRig(BodypartType.Hand_L).position;
		((Component)r).transform.position = character.GetBodypartRig(BodypartType.Hand_R).position;
		if (character.IsSliding() && character.data.outOfStaminaFor > 2f)
		{
			HandlePart(l, ((Component)l).transform.position);
			HandlePart(r, ((Component)r).transform.position);
		}
		else
		{
			SetPartOn(l, on: false);
			SetPartOn(r, on: false);
		}
	}

	private void HandlePart(ParticleSystem part, Vector3 position)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		RaycastHit val = HelperFunctions.LineCheck(position, position - character.data.groundNormal * 0.3f, HelperFunctions.LayerType.Terrain, 0f, (QueryTriggerInteraction)1);
		if (Object.op_Implicit((Object)(object)val.transform))
		{
			SetPartOn(part, on: true);
		}
		else
		{
			SetPartOn(part, on: false);
		}
	}

	private void SetPartOn(ParticleSystem part, bool on)
	{
		if (on && !part.isPlaying)
		{
			part.Play(true);
		}
		else if (!on && part.isPlaying)
		{
			part.Stop(true);
		}
	}
}
