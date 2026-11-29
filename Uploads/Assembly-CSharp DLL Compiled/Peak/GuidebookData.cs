using System;
using UnityEngine;
using Zorro.Core;

namespace Peak;

public class GuidebookData
{
	[Flags]
	public enum GUIDEBOOKPAGEFLAGS
	{
		None = 0,
		Intro = 1,
		Mushrooms = 2,
		Campfire = 4,
		Revival = 8,
		BodyHeat = 0x10,
		Sleepy = 0x20,
		Awake = 0x40,
		Crashout = 0x80,
		Zombies = 0x100,
		BurningSun = 0x200,
		Ghost = 0x400,
		Amulet1 = 0x800,
		Amulet2 = 0x1000,
		Amulet3 = 0x2000,
		Amulet4 = 0x4000,
		ScoutsHonor = 0x8000,
		Poison = 0x10000,
		Magma = 0x20000,
		Gloom = 0x40000
	}

	private GUIDEBOOKPAGEFLAGS _loadedGuideBook;

	public GUIDEBOOKPAGEFLAGS seenGuidebookPages
	{
		get
		{
			if (!HasInitialized)
			{
				LoadGuidebookPagesSeen();
			}
			if (!HasInitialized)
			{
				Debug.LogWarning((object)"Accessing guidebook page record before we've loaded them in. This will be wrong!");
			}
			return _loadedGuideBook;
		}
		set
		{
			_loadedGuideBook = value;
		}
	}

	public bool HasInitialized { get; private set; }

	private int ProgressTowardsBookwormBadge => Mathf.Clamp(CountPagesSeen(), 0, 8);

	public void LoadGuidebookPagesSeen()
	{
		int value = 0;
		if (AchievementManager.Initialized)
		{
			Singleton<AchievementManager>.Instance.GetSteamStatInt(STEAMSTATTYPE.SeenGuidebookPages, out value);
			GUIDEBOOKPAGEFLAGS gUIDEBOOKPAGEFLAGS = (GUIDEBOOKPAGEFLAGS)value;
			if (_loadedGuideBook != GUIDEBOOKPAGEFLAGS.None)
			{
				Debug.LogWarning((object)($"We set guidebook pages before loading from Steam: {_loadedGuideBook}. " + "Will add these to the record."));
			}
			_loadedGuideBook |= gUIDEBOOKPAGEFLAGS;
			HasInitialized = true;
			if (Application.isEditor)
			{
				DebugSeenPages();
			}
			TestBookwormAchievement();
		}
	}

	public void PushGuidebookPagesSeen()
	{
		if (!HasInitialized)
		{
			LoadGuidebookPagesSeen();
		}
		if (HasInitialized)
		{
			Singleton<AchievementManager>.Instance.SetSteamStat(STEAMSTATTYPE.SeenGuidebookPages, (int)_loadedGuideBook);
			Singleton<AchievementManager>.Instance.SetSteamStat(STEAMSTATTYPE.TotalPagesRead, ProgressTowardsBookwormBadge);
		}
		else
		{
			Debug.LogWarning((object)"Can't update guidebook stat because the AchievementManager isn't initialized yet!");
		}
	}

	public void DebugSeenPages()
	{
		string text = "";
		foreach (object value in Enum.GetValues(typeof(GUIDEBOOKPAGEFLAGS)))
		{
			bool flag = seenGuidebookPages.HasFlag((GUIDEBOOKPAGEFLAGS)value);
			text += $"{value} : {flag}\n";
		}
	}

	public bool IsPageSeen(GUIDEBOOKPAGEFLAGS page)
	{
		return seenGuidebookPages.HasFlag(page);
	}

	public int CountPagesSeen()
	{
		int num = 0;
		foreach (GUIDEBOOKPAGEFLAGS value in Enum.GetValues(typeof(GUIDEBOOKPAGEFLAGS)))
		{
			if (value != GUIDEBOOKPAGEFLAGS.None && seenGuidebookPages.HasFlag(value))
			{
				num++;
			}
		}
		return num;
	}

	internal void SetPageSeen(GUIDEBOOKPAGEFLAGS page)
	{
		seenGuidebookPages |= page;
		TestBookwormAchievement();
	}

	private void TestBookwormAchievement()
	{
		if (IsPageSeen(GUIDEBOOKPAGEFLAGS.Crashout))
		{
			Singleton<AchievementManager>.Instance.ThrowAchievement(ACHIEVEMENTTYPE.BookwormBadge);
		}
	}
}
