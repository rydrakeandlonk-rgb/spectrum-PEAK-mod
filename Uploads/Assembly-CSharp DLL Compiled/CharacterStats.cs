using System;
using System.Collections.Generic;
using System.Linq;
using Peak.Dev;
using UnityEngine;
using Zorro.Core;
using Zorro.Core.CLI;
using Zorro.Core.Serizalization;

public class CharacterStats : MonoBehaviour
{
	public struct SyncData : IBinarySerializable, IPrettyPrintable
	{
		public const int MaxAllowedSize = 512;

		public List<EndScreen.TimelineInfo> Timeline { get; private set; }

		public SyncData(List<EndScreen.TimelineInfo> timeline)
		{
			if (timeline.Count > 512)
			{
				Debug.LogError((object)$"Timeline should never be allowed to exceed {512}! Something is broken.");
				timeline = Downsample(timeline, 512);
			}
			Timeline = timeline;
		}

		public void Serialize(BinarySerializer serializer)
		{
			int num = Timeline.Count;
			if (num > 512)
			{
				num = 512;
				while (Timeline.Count > 512)
				{
					Timeline.RemoveAt(512);
				}
			}
			serializer.WriteUshort((ushort)num);
			foreach (EndScreen.TimelineInfo item in Timeline)
			{
				serializer.WriteByte((byte)item.biome);
				serializer.WriteUshort(item.heightRecord);
				serializer.WriteUshort(item.timestamp);
				serializer.WriteByte((byte)item.Note);
			}
		}

		public void Deserialize(BinaryDeserializer deserializer)
		{
			ushort num = deserializer.ReadUShort();
			Timeline = new List<EndScreen.TimelineInfo>(num);
			for (int i = 0; i < num; i++)
			{
				Biome.BiomeType biomeType = (Biome.BiomeType)deserializer.ReadByte();
				ushort height = deserializer.ReadUShort();
				ushort time = deserializer.ReadUShort();
				EndScreen.TimelineNote note = (EndScreen.TimelineNote)deserializer.ReadByte();
				Timeline.Add(new EndScreen.TimelineInfo(biomeType, height, time, note));
			}
		}

		public string ToPrettyString()
		{
			if (Timeline.Count < 2)
			{
				return $"{Timeline.Count} entries";
			}
			string text = $"{Timeline.Count} entries |  ";
			string text2 = $"{Timeline[0].timestamp}sec/{Timeline[0].heightRecord}units => ";
			List<EndScreen.TimelineInfo> timeline = Timeline;
			object arg = timeline[timeline.Count - 1].timestamp;
			List<EndScreen.TimelineInfo> timeline2 = Timeline;
			return text + text2 + $"{arg}sec/{timeline2[timeline2.Count - 1].heightRecord}units";
		}
	}

	public const float peakHeightInUnits = 1200f;

	private Character character;

	public float heightInUnits;

	public float heightInMeters;

	public static float unitsToMeters = 1.6f;

	private float tick;

	public float tickRate = 1f;

	private static float debugTickScaler = 1f;

	public List<EndScreen.TimelineInfo> timelineInfo = new List<EndScreen.TimelineInfo>();

	public bool won;

	public bool wonViaNadir;

	public bool lost;

	public bool somebodyElseWon;

	public bool justDied;

	public bool justPassedOut;

	public bool justRevived;

	private int _frameInitialized = int.MaxValue;

	private float _timeAwoken;

	private const float BasicallyFlat = 0.5f;

	public bool CanRecord
	{
		get
		{
			if (!won)
			{
				return !lost;
			}
			return false;
		}
	}

	public bool IsInitialized
	{
		get
		{
			return Time.frameCount >= _frameInitialized;
		}
		set
		{
			if (value)
			{
				_frameInitialized = Time.frameCount;
			}
		}
	}

	private void Awake()
	{
		character = ((Component)this).GetComponentInParent<Character>();
		_timeAwoken = Time.time;
		if (!GameHandler.IsInGameplayScene)
		{
			((Behaviour)this).enabled = false;
		}
	}

	public void GetCaughtUp(SyncData reconnectData, bool wasRevived)
	{
		if (timelineInfo.Count > 0 || IsInitialized)
		{
			Debug.LogWarning((object)("Uh oh! Sent scout report history even though we've already initialized " + $"and recorded {timelineInfo.Count} new entries. Clearing them"));
			timelineInfo.Clear();
		}
		timelineInfo = reconnectData.Timeline;
		IsInitialized = true;
		tick = 0f;
		justRevived = wasRevived;
	}

	private void CheckHeightAchievement()
	{
		if (character.IsLocal && !character.data.dead && !character.warping && character.data.sinceDead > tickRate)
		{
			Singleton<AchievementManager>.Instance.RecordMaxHeight(Mathf.RoundToInt(heightInMeters));
		}
	}

	private void Update()
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		if (((Time.timeSinceLevelLoad < 3f || !IsInitialized) && Time.time - _timeAwoken < 5f) || character.warping)
		{
			return;
		}
		if (!IsInitialized)
		{
			if (Object.op_Implicit((Object)(object)Singleton<MapHandler>.Instance))
			{
				Debug.LogWarning((object)"What da heck!! Failed to initialize 5 seconds into waking up. Something is donked.");
				IsInitialized = true;
				Record();
			}
			return;
		}
		heightInUnits = character.HipPos().y;
		heightInMeters = Mathf.RoundToInt(heightInUnits * unitsToMeters);
		tick += Time.deltaTime;
		if (tick > tickRate && CanRecord)
		{
			CheckHeightAchievement();
			Record();
		}
	}

	public void Initialize()
	{
		_frameInitialized = Time.frameCount;
	}

	public EndScreen.TimelineInfo GetFirstTimelineInfo()
	{
		return timelineInfo[0];
	}

	public EndScreen.TimelineInfo GetFinalTimelineInfo()
	{
		List<EndScreen.TimelineInfo> list = timelineInfo;
		return list[list.Count - 1];
	}

	public static int UnitsToMeters(float units)
	{
		return Mathf.RoundToInt(Mathf.Min(units, 1200f) * unitsToMeters);
	}

	public static List<EndScreen.TimelineInfo> Downsample(List<EndScreen.TimelineInfo> originalSeries, int numSamplesNeeded)
	{
		int count = originalSeries.Count - numSamplesNeeded;
		return originalSeries.Take(1).Skip(count).Take(numSamplesNeeded - 1)
			.ToList();
	}

	public void Record(bool useOverridePosition = false, float overrideHeight = 0f)
	{
		_ = IsInitialized;
		if (!Object.op_Implicit((Object)(object)Singleton<MapHandler>.Instance) || !CanRecord)
		{
			return;
		}
		tick = 0f;
		float num = (useOverridePosition ? overrideHeight : heightInUnits);
		if (num > 1200f)
		{
			return;
		}
		Biome.BiomeType currentBiome = Singleton<MapHandler>.Instance.GetCurrentBiome();
		EndScreen.TimelineInfo item = new EndScreen.TimelineInfo(currentBiome, num, RunManager.Instance.TimeSinceRunStarted * debugTickScaler);
		if (currentBiome == Biome.BiomeType.Void && timelineInfo.Any())
		{
			List<EndScreen.TimelineInfo> list = timelineInfo;
			if (list[list.Count - 1].biome != Biome.BiomeType.Void)
			{
				item.communed = true;
				goto IL_011f;
			}
		}
		if (justDied)
		{
			justDied = false;
			item.died = true;
		}
		else if (character.data.dead)
		{
			item.dead = true;
		}
		else if (justRevived)
		{
			justRevived = false;
			item.revived = true;
		}
		else if (justPassedOut)
		{
			justPassedOut = false;
			item.justPassedOut = true;
		}
		else if (character.data.passedOut)
		{
			item.passedOut = true;
		}
		goto IL_011f;
		IL_011f:
		timelineInfo.Add(item);
		if (timelineInfo.Count > 512)
		{
			_ = timelineInfo.Count;
			Simplify();
		}
	}

	private void Simplify()
	{
		for (int num = timelineInfo.Count - 2; num > 0; num--)
		{
			float height = timelineInfo[num + 1].height;
			if (timelineInfo[num].Note == EndScreen.TimelineNote.None && Mathf.Abs(height - timelineInfo[num - 1].height) < 0.5f)
			{
				timelineInfo.RemoveAt(num);
			}
		}
		if (timelineInfo.Count <= 512)
		{
			return;
		}
		Debug.LogWarning((object)($"Even after simplification, timeline data still has {timelineInfo.Count} entries! " + "Just going to try cutting it in half!"));
		int num2 = 1;
		bool flag = false;
		for (int num3 = timelineInfo.Count - 2; num3 > 0; num3--)
		{
			if (num2 <= 0)
			{
				if (num2 < 0)
				{
					Debug.LogError((object)("Something is wrong with our math! cutsToMake should never go below zero," + $" but it is {num2}"));
				}
				num2 = 1;
			}
			else if (timelineInfo[num3].Note == EndScreen.TimelineNote.None)
			{
				timelineInfo.RemoveAt(num3);
				num2--;
			}
			else if (flag)
			{
				num2++;
				flag = false;
			}
			else
			{
				flag = true;
			}
		}
		if (num2 > 1)
		{
			Debug.LogWarning((object)$"Finished simplifying with {num2 - 1} excess cuts. ");
		}
		int num4 = Math.Max(0, timelineInfo.Count - 512);
		if (num4 > 0)
		{
			Debug.LogError((object)($"Finished simplifying and STILL over size. We need to make {num4} more arbitrary cuts " + "to fit the timeline into the SyncData! Lopping off the start entries"));
			timelineInfo = timelineInfo.Take(1).Skip(num4).Take(511)
				.ToList();
		}
	}

	public void FixLastEntry()
	{
		List<EndScreen.TimelineInfo> list = this.timelineInfo;
		EndScreen.TimelineInfo timelineInfo = list[list.Count - 1];
		float height = (wonViaNadir ? 1200f : timelineInfo.height);
		List<EndScreen.TimelineInfo> list2 = this.timelineInfo;
		list2[list2.Count - 1] = new EndScreen.TimelineInfo(Biome.BiomeType.Peak, height, timelineInfo.time, EndScreen.TimelineNote.Won);
	}

	public void Win()
	{
		won = true;
		if (Object.op_Implicit((Object)(object)Singleton<MapHandler>.Instance) && Singleton<MapHandler>.Instance.inNadir)
		{
			Singleton<AchievementManager>.Instance.ThrowAchievement(ACHIEVEMENTTYPE.RuleZeroBadge);
			wonViaNadir = true;
		}
		if (character.IsLocal)
		{
			GlobalEvents.TriggerLocalCharacterWonRun();
		}
	}

	public void Lose(bool somebodyElseWon)
	{
		lost = true;
		this.somebodyElseWon = somebodyElseWon;
	}

	[ConsoleCommand]
	public static void DebugTickRate(float val)
	{
		CharacterStats[] array = Object.FindObjectsByType<CharacterStats>((FindObjectsSortMode)0);
		foreach (CharacterStats obj in array)
		{
			debugTickScaler = obj.tickRate / val;
			obj.tickRate = val;
		}
	}
}
