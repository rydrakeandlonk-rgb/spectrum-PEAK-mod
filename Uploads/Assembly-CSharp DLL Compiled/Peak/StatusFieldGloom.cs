using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Peak;

public class StatusFieldGloom : StatusFieldBounds
{
	[FormerlySerializedAs("lostDistanceThreshold")]
	[SerializeField]
	private float sightDistanceThreshold = 60f;

	public AudioSource ambience;

	public float ambienceOutOfFog = 0.3f;

	public float ambienceInFog = 0.6f;

	private List<Character> LostCharacters = new List<Character>();

	public float InFogSightDistance => sightDistanceThreshold;

	public override void TickStatus()
	{
		if (RunSettings.GetValue(RunSettings.SETTINGTYPE.Hazard_SleepyGloom) != 0)
		{
			base.TickStatus();
		}
	}

	protected override void Update()
	{
		base.Update();
		if (Object.op_Implicit((Object)(object)ambience))
		{
			ambience.volume = Mathf.Lerp(ambience.volume, characterInField ? ambienceInFog : ambienceOutOfFog, Time.deltaTime * 4f);
		}
	}

	public override bool PointInField(Vector3 point)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (!base.PointInField(point))
		{
			return false;
		}
		if (GloomSafeZone.TryGetClosestSafeZone(point, out var closestZone, out var _, forSafety: true) && closestZone.PointInProtectionRadius(point))
		{
			return false;
		}
		return true;
	}

	public bool CharacterCanSeePoint(Character seeker, Vector3 target)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		if (seeker.data.dead || seeker.data.fullyPassedOut)
		{
			return false;
		}
		Transform val = ((Character.localCharacter == seeker) ? ((Component)MainCamera.instance.cam).transform : seeker.GetBodypart(BodypartType.Head).transform);
		if (PointInField(val.position) != PointInField(target))
		{
			return false;
		}
		Vector3 val2 = target - val.position;
		float num = (PointInField(val.position) ? sightDistanceThreshold : 300f);
		if (val2.magnitude < num)
		{
			return MainCamera.PointWouldBeInFieldOfView(val.position, Quaternion.LookRotation(seeker.data.lookDirection), target, 0.9f);
		}
		return false;
	}

	public bool AnyoneCanSee(List<Character> allScouts, Character potentiallyLost)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		foreach (Character allScout in allScouts)
		{
			if (allScout != potentiallyLost && (!(Vector3.Distance(allScout.Center, potentiallyLost.Center) > sightDistanceThreshold) || CharacterCanSeePoint(allScout, potentiallyLost.Center)))
			{
				return true;
			}
		}
		return false;
	}

	public bool AnyoneCanSee(List<Character> allScouts, Vector3 point)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		foreach (Character allScout in allScouts)
		{
			if (CharacterCanSeePoint(allScout, point))
			{
				return true;
			}
		}
		return false;
	}

	public IEnumerable<Character> CharactersWhomstCannotSee(List<Character> allCharacters, Character lostCharacter)
	{
		foreach (Character allCharacter in allCharacters)
		{
			if (lostCharacter != allCharacter && !allCharacter.data.dead && !(Vector3.Distance(allCharacter.Center, lostCharacter.Center) < sightDistanceThreshold))
			{
				yield return allCharacter;
			}
		}
	}

	private void RefreshLostCharacters()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		LostCharacters.Clear();
		List<Character> allPlayerCharacters = PlayerHandler.GetAllPlayerCharacters();
		for (int i = 0; i < allPlayerCharacters.Count; i++)
		{
			Character character = allPlayerCharacters[i];
			for (int j = i + 1; j < allPlayerCharacters.Count; j++)
			{
				Character character2 = allPlayerCharacters[j];
				if (!CharacterCanSeePoint(character, character2.Center) || !CharacterCanSeePoint(character2, character.Center))
				{
					if (!LostCharacters.Contains(character))
					{
						LostCharacters.Add(character);
					}
					if (!LostCharacters.Contains(character2))
					{
						LostCharacters.Add(character2);
					}
				}
			}
		}
	}

	private void OnDrawGizmosSelected()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = new Color(0.63f, 0.43f, 1f, 0.7f);
		Gizmos.DrawCube(((Component)this).transform.position, new Vector3(444f, 0f, 444f));
	}
}
