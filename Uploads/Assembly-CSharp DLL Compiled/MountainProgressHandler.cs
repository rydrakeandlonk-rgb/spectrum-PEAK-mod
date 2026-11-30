using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zorro.Core;

public class MountainProgressHandler : Singleton<MountainProgressHandler>
{
	[Serializable]
	public class ProgressPoint
	{
		public Transform transform;

		public string title;

		public AudioClip clip;

		public ACHIEVEMENTTYPE achievement;

		public Biome.BiomeType biome;

		public bool Reached { get; set; }

		public string localizedTitle => LocalizedText.GetText(title);
	}

	private bool _isInitialized;

	public ProgressPoint[] progressPoints;

	public ProgressPoint tombProgressPoint;

	private List<Biome.BiomeType> _skippedBiomes;

	public int debugProgress;

	public int JoinedInSegment { get; private set; } = -1;

	public int maxProgressPointReached { get; private set; }

	private void Start()
	{
		InitProgressPoints();
		GameHandler.GetService<RichPresenceService>().SetState(RichPresenceState.Status_Shore);
	}

	private void InitProgressPoints()
	{
		if (!Object.op_Implicit((Object)(object)Singleton<MapHandler>.Instance) || _isInitialized)
		{
			return;
		}
		maxProgressPointReached = -1;
		_skippedBiomes = new List<Biome.BiomeType>();
		List<ProgressPoint> list = new List<ProgressPoint>();
		foreach (Biome.BiomeType biomeInCurrentMap in Singleton<MapHandler>.Instance.biomes)
		{
			IEnumerable<ProgressPoint> collection = progressPoints.Where((ProgressPoint point) => point.biome == biomeInCurrentMap);
			list.AddRange(collection);
		}
		list.Add(progressPoints.Last());
		progressPoints = list.ToArray();
		_isInitialized = true;
	}

	public void SetSegmentComplete(int segment)
	{
		ProgressPoint progressPoint = progressPoints[segment];
		progressPoint.Reached = true;
		TriggerReached(progressPoint);
		if (segment > maxProgressPointReached)
		{
			maxProgressPointReached = segment;
		}
	}

	public static void JumpToSegment(int segment, float delayTitle = 5f)
	{
		Singleton<MountainProgressHandler>.Instance.InitProgressPoints();
		for (int i = 0; i < segment; i++)
		{
			ProgressPoint progressPoint = Singleton<MountainProgressHandler>.Instance.progressPoints[i];
			progressPoint.Reached = true;
			if (i != segment)
			{
				MarkBiomeSkipped(progressPoint.biome);
			}
		}
		Singleton<MountainProgressHandler>.Instance.JoinedInSegment = segment - 1;
		SetRichPresence(Singleton<MountainProgressHandler>.Instance.progressPoints[segment]);
		if (segment > Singleton<MountainProgressHandler>.Instance.maxProgressPointReached)
		{
			Singleton<MountainProgressHandler>.Instance.maxProgressPointReached = segment;
		}
	}

	public static void DisplaySegmentTitleAfterDelay(int segment, float delay)
	{
		((MonoBehaviour)Singleton<MountainProgressHandler>.Instance).StartCoroutine(ShowTitleLater());
		IEnumerator ShowTitleLater()
		{
			ProgressPoint progressPoint = Singleton<MountainProgressHandler>.Instance.progressPoints[segment];
			yield return (object)new WaitForSeconds(delay);
			GUIManager.instance.SetHeroTitle(progressPoint.localizedTitle, progressPoint.clip);
		}
	}

	public static void MarkBiomeSkipped(Biome.BiomeType biome)
	{
		Singleton<MountainProgressHandler>.Instance._skippedBiomes.Add(biome);
	}

	private void Update()
	{
		CheckProgress();
	}

	public void CheckProgress(bool playAnimation = true)
	{
		if (!Object.op_Implicit((Object)(object)Singleton<MapHandler>.Instance))
		{
			((Behaviour)this).enabled = false;
		}
		else
		{
			if (!Object.op_Implicit((Object)(object)Character.localCharacter) || Character.localCharacter.data.dead)
			{
				return;
			}
			for (int num = progressPoints.Length - 1; num >= 0; num--)
			{
				if (!progressPoints[num].Reached)
				{
					if ((Object)(object)progressPoints[num].transform != (Object)null)
					{
						progressPoints[num].Reached = CheckReached(progressPoints[num]);
					}
					if (playAnimation && progressPoints[num].Reached)
					{
						TriggerReached(progressPoints[num], num > maxProgressPointReached);
					}
				}
				if (progressPoints[num].Reached && num > maxProgressPointReached)
				{
					maxProgressPointReached = num;
				}
			}
		}
	}

	public void DebugTriggerReached()
	{
		TriggerReached(progressPoints[debugProgress]);
	}

	private static void SetRichPresence(ProgressPoint progressPoint)
	{
		GameHandler.GetService<RichPresenceService>().SetState(GetRichPresenceState(progressPoint));
		static RichPresenceState GetRichPresenceState(ProgressPoint p)
		{
			return p.title switch
			{
				"SHORE" => RichPresenceState.Status_Shore, 
				"TROPICS" => RichPresenceState.Status_Tropics, 
				"ALPINE" => RichPresenceState.Status_Alpine, 
				"MESA" => RichPresenceState.Status_Mesa, 
				"ROOTS" => RichPresenceState.Status_Roots, 
				"CALDERA" => RichPresenceState.Status_Caldera, 
				"THE KILN" => RichPresenceState.Status_Kiln, 
				"GLOOM" => RichPresenceState.Status_Gloom, 
				"THE CITADEL" => RichPresenceState.Status_Citadel, 
				"NADIR" => RichPresenceState.Status_Nadir, 
				"PEAK" => RichPresenceState.Status_Peak, 
				_ => RichPresenceState.Status_Shore, 
			};
		}
	}

	public void TriggerReached(ProgressPoint progressPoint, bool isFurthestPoint = true)
	{
		if (!(Time.time <= 2f))
		{
			CheckAreaAchievement(progressPoint);
			if (isFurthestPoint)
			{
				GUIManager.instance.SetHeroTitle(progressPoint.localizedTitle, progressPoint.clip);
				SetRichPresence(progressPoint);
			}
		}
	}

	public bool IsAtPeak(Transform tf)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return IsAtPeak(tf.position);
	}

	public bool IsAtPeak(Vector3 position)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (progressPoints == null || progressPoints.Length == 0)
		{
			return false;
		}
		return position.z > progressPoints.Last().transform.position.z;
	}

	private bool CheckReached(ProgressPoint point)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (!Object.op_Implicit((Object)(object)Character.localCharacter))
		{
			return false;
		}
		if (Character.localCharacter.Center.z > point.transform.position.z && !Character.localCharacter.data.dead && (Singleton<MapHandler>.Instance.BiomeIsPresent(point.biome) || point.biome == Biome.BiomeType.Peak))
		{
			return true;
		}
		return false;
	}

	private void CheckAreaAchievement(ProgressPoint pointReached)
	{
		if (!AchievementManager.Initialized)
		{
			return;
		}
		for (int i = 0; i < progressPoints.Length && !(progressPoints[i].title == pointReached.title); i++)
		{
			bool flag = i > JoinedInSegment;
			if ((progressPoints[i].achievement != ACHIEVEMENTTYPE.NONE) & flag)
			{
				Singleton<AchievementManager>.Instance.ThrowAchievement(progressPoints[i].achievement);
			}
			if (Object.op_Implicit((Object)(object)Character.localCharacter) && Character.localCharacter.data.dead)
			{
				continue;
			}
			if (i < progressPoints.Length - 1 && progressPoints[i + 1].biome == Biome.BiomeType.Peak && Singleton<MapHandler>.Instance.BiomeIsPresent(Biome.BiomeType.Swamp))
			{
				Singleton<AchievementManager>.Instance.TestNoTrapsAchievement();
			}
			if (!_skippedBiomes.Contains(progressPoints[i].biome))
			{
				if (progressPoints[i].biome == Biome.BiomeType.Mesa)
				{
					Singleton<AchievementManager>.Instance.TestCoolCucumberAchievement();
				}
				else if (progressPoints[i].biome == Biome.BiomeType.Alpine)
				{
					Singleton<AchievementManager>.Instance.TestBundledUpAchievement();
				}
				else if (progressPoints[i].biome == Biome.BiomeType.Roots)
				{
					Singleton<AchievementManager>.Instance.TestTreadLightlyAchievement();
				}
			}
		}
	}
}
