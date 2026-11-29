using System;
using System.Collections.Generic;
using System.Linq;
using Peak.Network;
using UnityEngine;

namespace Peak.Island;

public class GloomVoiceConfuser : MonoBehaviour, ILevelGenFinalizer
{
	[SerializeField]
	private StatusFieldGloom fogField;

	[SerializeField]
	private RavenPerch[] allPerches = Array.Empty<RavenPerch>();

	[SerializeField]
	[Min(0f)]
	private float voiceTheftCooldown = 15f;

	[SerializeField]
	[Min(0f)]
	private float lostTimeThreshold = 3f;

	[SerializeField]
	[Min(0f)]
	private float voiceThiefSpookDistance = 10f;

	[SerializeField]
	[Range(10f, 1000f)]
	private float idealPerchDistance = 50f;

	[SerializeField]
	[Range(50f, 100f)]
	private float maxInterestDistance = 50f;

	[SerializeField]
	[Range(50f, 160f)]
	private float validPerchBoundary = 130f;

	[SerializeField]
	[Min(0f)]
	private float theftDuration = 8f;

	[SerializeField]
	[Min(0f)]
	private float theftVariance = 3f;

	private bool _wasHost;

	private bool _isInitialized;

	private float _timeLastRavenAssigned;

	private Dictionary<int, float> _lostScoutTimers;

	private RavenPerch[] _validPerches;

	private List<int> pruningCache = new List<int>();

	public static RavenPerch[] AllPerches { get; private set; }

	private void Awake()
	{
		AllPerches = allPerches;
	}

	private void Initialize()
	{
		if (RunSettings.GetValue(RunSettings.SETTINGTYPE.Hazard_Ravens) == 0)
		{
			((Behaviour)this).enabled = false;
			return;
		}
		VoiceThief.Assignments.Clear();
		_lostScoutTimers = new Dictionary<int, float>();
		if (allPerches.Length == 0 || allPerches.Any((RavenPerch p) => (Object)(object)p == (Object)null))
		{
			CollectPerches(((Component)this).GetComponentInParent<BiomeSelector>());
			if (allPerches.Length == 0)
			{
				((Behaviour)this).enabled = false;
			}
		}
		_validPerches = allPerches.Where((RavenPerch p) =>
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			return p.CanSpawnVoiceStealRavens && Mathf.Abs(((Component)p).transform.position.x) < validPerchBoundary;
		}).ToArray();
		_isInitialized = true;
	}

	private void Update()
	{
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		if ((int)MapHandler.CurrentSegmentNumber < 3)
		{
			_wasHost = NetCode.Session.IsHost;
			return;
		}
		if (!_isInitialized)
		{
			Initialize();
		}
		if (NetCode.Session.IsHost && (int)MapHandler.CurrentSegmentNumber > 3)
		{
			DismissAllRavens();
			((Behaviour)this).enabled = false;
			return;
		}
		if (NetCode.Session.IsHost && !_wasHost)
		{
			TakeOverAuthority();
			_wasHost = true;
			return;
		}
		PruneThiefAssignments();
		List<Character> allPlayerCharacters = PlayerHandler.GetAllPlayerCharacters();
		bool flag = AllScoutsFoundEachOther(allPlayerCharacters);
		VoiceThief value;
		foreach (KeyValuePair<int, VoiceThief> assignment in VoiceThief.Assignments)
		{
			assignment.Deconstruct(out var key, out value);
			int actorID = key;
			VoiceThief voiceThief = value;
			if (voiceThief.IsLeaving || !voiceThief.IsAssigned)
			{
				continue;
			}
			if (!PlayerHandler.TryGetCharacter(actorID, out var character) && NetCode.Session.IsHost)
			{
				voiceThief.FlyAway();
				continue;
			}
			bool flag2 = (Object)(object)Character.localCharacter == (Object)(object)character;
			bool flag3 = !flag2 && fogField.CharacterCanSeePoint(Character.localCharacter, character.Center);
			bool flag4 = !flag2 && !fogField.PointInField(Character.localCharacter.Head) && !fogField.PointInField(character.Head);
			bool flag5 = !PlayerHandler.IsAnyPlayerNear(((Component)voiceThief).transform.position, maxInterestDistance) || voiceThief.TimeUntilLostInterest <= 0f;
			if ((NetCode.Session.IsHost && ((flag | flag5) || VictimHasNoVoiceToSteal(voiceThief, character))) || LocalCharacterSpookedThief(voiceThief, character))
			{
				if (!flag && !flag5)
				{
					VictimHasNoVoiceToSteal(voiceThief, character);
				}
				voiceThief.FlyAway();
			}
			else
			{
				bool flag6 = !((flag3 || character.refs.afflictions.isStruggling) | flag4);
				if (voiceThief.CurrentlyStealing != flag6)
				{
					voiceThief.SetActivelyStealing(flag6);
				}
			}
		}
		if (!NetCode.Session.IsHost || allPlayerCharacters.Count < 2)
		{
			return;
		}
		if (flag)
		{
			_lostScoutTimers.Clear();
			return;
		}
		foreach (Character item in allPlayerCharacters)
		{
			int actorNumber = item.player.GetActorNumber();
			_lostScoutTimers.TryAdd(actorNumber, 0f);
			if (CouldAssignRaven(item))
			{
				_lostScoutTimers[actorNumber] += Time.deltaTime;
				if (_lostScoutTimers[actorNumber] > lostTimeThreshold && TryFindBestPerch(allPlayerCharacters, item, out var bestPerch))
				{
					AssignVoiceThief(item, bestPerch);
				}
			}
			else if (VoiceThief.Assignments.TryGetValue(actorNumber, out value))
			{
				_lostScoutTimers[actorNumber] += Time.deltaTime;
			}
			else if (!fogField.CharacterInField(item) && _lostScoutTimers[actorNumber] > 0f)
			{
				_lostScoutTimers[actorNumber] = 0f;
			}
		}
	}

	private void PruneThiefAssignments()
	{
		pruningCache.Clear();
		foreach (var (item, voiceThief2) in VoiceThief.Assignments)
		{
			if ((Object)(object)voiceThief2 == (Object)null)
			{
				pruningCache.Add(item);
			}
		}
		_ = pruningCache.Count;
		_ = 0;
		foreach (int item2 in pruningCache)
		{
			VoiceThief.Assignments.Remove(item2);
		}
	}

	public void OnLevelGenFinished()
	{
		CollectPerches();
	}

	private void TakeOverAuthority()
	{
		DismissAllRavens();
		foreach (int key in _lostScoutTimers.Keys)
		{
			_lostScoutTimers[key] = 0f;
		}
	}

	private void DismissAllRavens()
	{
		List<VoiceThief> list = new List<VoiceThief>();
		RavenPerch[] array = allPerches;
		foreach (RavenPerch ravenPerch in array)
		{
			if (ravenPerch.IsOccupied)
			{
				list.Add(ravenPerch.PerchedRaven);
			}
		}
		foreach (VoiceThief item in list)
		{
			if (((Component)item).gameObject.activeInHierarchy)
			{
				item.FlyAway();
			}
		}
		VoiceThief.Assignments.Clear();
	}

	private bool CouldAssignRaven(Character potentiallyLost)
	{
		if (!NetCode.Session.IsHost)
		{
			return false;
		}
		bool num = Time.time - potentiallyLost.refs.voicePositionProvider.TimeOverrideLastCleared < voiceTheftCooldown || Time.time - _timeLastRavenAssigned < voiceTheftCooldown;
		bool flag = VoiceThief.Assignments.TryGetValue(potentiallyLost.player.GetActorNumber(), out var value) && (Object)(object)value != (Object)null;
		if (num | flag)
		{
			return false;
		}
		return fogField.CharacterInField(potentiallyLost);
	}

	private bool AllScoutsFoundEachOther(List<Character> allScouts)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < allScouts.Count - 1; i++)
		{
			for (int j = i + 1; j < allScouts.Count; j++)
			{
				if (Vector3.Distance(allScouts[i].Center, allScouts[j].Center) > fogField.InFogSightDistance)
				{
					return false;
				}
			}
		}
		return true;
	}

	private bool LocalCharacterSpookedThief(VoiceThief thief, Character victim)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		Character localCharacter = Character.localCharacter;
		if (localCharacter.data.dead || localCharacter.data.passedOut || localCharacter.warping || localCharacter == victim)
		{
			return false;
		}
		Vector3 position = ((Component)thief).transform.position;
		if (Vector3.Distance(position, localCharacter.Center) < voiceThiefSpookDistance)
		{
			return fogField.CharacterCanSeePoint(localCharacter, position);
		}
		return false;
	}

	private bool VictimHasNoVoiceToSteal(VoiceThief thief, Character victim)
	{
		if (!NetCode.Session.IsHost)
		{
			return false;
		}
		if (Time.time - victim.refs.voicePositionProvider.TimeOverrideLastSet < voiceTheftCooldown / 2f || !thief.IsAssigned)
		{
			return false;
		}
		return victim.data.dead;
	}

	private bool TryFindBestPerch(List<Character> allScouts, Character lostScout, out RavenPerch bestPerch)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		bestPerch = null;
		float num = float.MaxValue;
		RavenPerch[] validPerches = _validPerches;
		foreach (RavenPerch ravenPerch in validPerches)
		{
			bool flag = false;
			if (!ravenPerch.CanSpawnVoiceStealRavens || (ravenPerch.IsOccupied && ravenPerch.PerchedRaven.IsLeaving))
			{
				continue;
			}
			Vector3 position = ((Component)ravenPerch).transform.position;
			float num2 = 0f;
			int num3 = 0;
			foreach (Character allScout in allScouts)
			{
				if (allScout.data.fullyConscious && !((Object)(object)allScout == (Object)(object)lostScout))
				{
					if (!ravenPerch.IsOccupied && fogField.CharacterCanSeePoint(allScout, position))
					{
						flag = true;
						break;
					}
					num3++;
					float num4 = Mathf.Abs(Vector3.Distance(allScout.Center, position) - idealPerchDistance);
					num2 += num4;
				}
			}
			if (num3 == 0)
			{
				return false;
			}
			if (!flag)
			{
				float num5 = num2 / (float)num3;
				if (num5 < num)
				{
					bestPerch = ravenPerch;
					num = num5;
				}
			}
		}
		return (Object)(object)bestPerch != (Object)null;
	}

	private void AssignVoiceThief(Character victim, RavenPerch ravenPerch)
	{
		_timeLastRavenAssigned = Time.time;
		int actorNumber = victim.player.GetActorNumber();
		VoiceThief voiceThief = ravenPerch.SpawnOrGetPerchedRaven();
		float duration = Random.Range(Mathf.Max(0f, theftDuration - theftVariance), theftDuration + theftVariance);
		_lostScoutTimers[actorNumber] = 0f - theftDuration + theftVariance;
		voiceThief.AssignVictim(actorNumber, duration);
	}

	public void CollectPerches(BiomeSelector biomeParent)
	{
		foreach (BiomeSelector.BiomeOption biome in biomeParent.Biomes)
		{
			if (((Behaviour)biome.biomeParent).isActiveAndEnabled && TryCollectPerches(((Component)biome.biomeParent).transform))
			{
				break;
			}
		}
	}

	private bool TryCollectPerches(Transform root)
	{
		allPerches = ((Component)root).GetComponentsInChildren<RavenPerch>();
		return allPerches.Length != 0;
	}

	private void CollectPerches()
	{
		CollectPerches(((Component)this).GetComponentInParent<BiomeSelector>());
		_validPerches = allPerches.Where((RavenPerch p) =>
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			return p.CanSpawnVoiceStealRavens && Mathf.Abs(((Component)p).transform.position.x) < validPerchBoundary;
		}).ToArray();
	}

	private void CollectDebugPerches()
	{
		float num = validPerchBoundary;
		validPerchBoundary = float.MaxValue;
		TryCollectPerches(((Component)this).transform);
		validPerchBoundary = num;
	}
}
