using Zorro.Core;
using Zorro.Core.CLI;

public static class Ascents
{
	internal static int _currentAscent;

	public const int MAX_ASCENT = 9;

	public const float HUNGER_RATE_LOW = 0.7f;

	public const float HUNGER_RATE_HIGH = 1.6f;

	public const float CLIMB_STAMINA_MULTIPLIER_LOW = 0.7f;

	public const float CLIMB_STAMINA_MULTIPLIER_HIGH = 1.4f;

	public const float STAMINA_MULTIPLIER_GRAPPLEMODE = 4f;

	public static int currentAscent
	{
		get
		{
			return _currentAscent;
		}
		set
		{
			_currentAscent = value;
		}
	}

	public static bool shouldSpawnZombie
	{
		get
		{
			if (RunSettings.GetValue(RunSettings.SETTINGTYPE.Hazard_Zombies) == 0)
			{
				return false;
			}
			if (currentAscent < 0)
			{
				return false;
			}
			return true;
		}
	}

	public static bool shouldRequireNadir => currentAscent >= 8;

	public static bool fogEnabled
	{
		get
		{
			if (RunSettings.IsCustomRun)
			{
				return RunSettings.GetValue(RunSettings.SETTINGTYPE.Fog) > 0;
			}
			return currentAscent >= 0;
		}
	}

	public static float fallDamageMultiplier
	{
		get
		{
			if (currentAscent >= 1)
			{
				return 2f;
			}
			return RunSettings.GetValue(RunSettings.SETTINGTYPE.FallDamage) switch
			{
				0 => 0f, 
				1 => 0.5f, 
				2 => 1f, 
				3 => 2f, 
				_ => 1f, 
			};
		}
	}

	public static float etcDamageMultiplier
	{
		get
		{
			if (RunSettings.IsCustomRun)
			{
				switch (RunSettings.GetValue(RunSettings.SETTINGTYPE.EtcDamage))
				{
				case 0:
					return 0f;
				case 1:
					return 0.5f;
				case 2:
					return 1f;
				case 3:
					return 2f;
				}
			}
			return 1f;
		}
	}

	public static float hungerRateMultiplier
	{
		get
		{
			if (RunSettings.IsCustomRun)
			{
				switch (RunSettings.GetValue(RunSettings.SETTINGTYPE.HungerRate))
				{
				case 0:
					return 0f;
				case 1:
					return 0.7f;
				case 2:
					return 1f;
				case 3:
					return 1.6f;
				}
			}
			if (currentAscent == -1)
			{
				return 0.7f;
			}
			if (currentAscent >= 2)
			{
				return 1.6f;
			}
			return 1f;
		}
	}

	public static int itemWeightModifier
	{
		get
		{
			if (RunSettings.IsCustomRun)
			{
				switch (RunSettings.GetValue(RunSettings.SETTINGTYPE.ItemWeight))
				{
				case 0:
					return -1;
				case 1:
					return 0;
				case 2:
					return 1;
				}
			}
			if (currentAscent < 3)
			{
				return 0;
			}
			return 1;
		}
	}

	public static bool shouldSpawnFlare
	{
		get
		{
			if (RunSettings.IsCustomRun)
			{
				return RunSettings.GetValue(RunSettings.SETTINGTYPE.FlaresAtPeak) > 0;
			}
			return currentAscent < 4;
		}
	}

	public static bool isNightCold
	{
		get
		{
			if (RunSettings.IsCustomRun)
			{
				return RunSettings.GetValue(RunSettings.SETTINGTYPE.ColdNight) == 1;
			}
			return currentAscent >= 5;
		}
	}

	public static float nightColdRate => 0.005f;

	public static float startingCurse
	{
		get
		{
			if (currentAscent < 7)
			{
				return 0f;
			}
			return 0.1f;
		}
	}

	public static float revivalCurse
	{
		get
		{
			if (currentAscent < 7)
			{
				return 0.05f;
			}
			return 0.15f;
		}
	}

	public static bool canReviveDead
	{
		get
		{
			if (RunSettings.IsCustomRun)
			{
				return RunSettings.GetValue(RunSettings.SETTINGTYPE.RevivalAllowed) > 0;
			}
			return true;
		}
	}

	public static float climbStaminaMultiplier
	{
		get
		{
			if (RunSettings.IsCustomRun)
			{
				float num = 1f;
				switch (RunSettings.GetValue(RunSettings.SETTINGTYPE.ClimbingStaminaUsage))
				{
				case 0:
					num = 0f;
					break;
				case 1:
					num = 0.7f;
					break;
				case 2:
					num = 1f;
					break;
				case 3:
					num = 1.4f;
					break;
				}
				if (RunSettings.GetValue(RunSettings.SETTINGTYPE.GrappleMode) == 1)
				{
					return 4f * num;
				}
				return num;
			}
			if (currentAscent >= 6)
			{
				return 1.4f;
			}
			if (currentAscent == -1)
			{
				return 0.7f;
			}
			return 1f;
		}
	}

	[ConsoleCommand]
	public static void UnlockAll()
	{
		Singleton<AchievementManager>.Instance.SetSteamStat(STEAMSTATTYPE.MaxAscent, 7);
	}

	[ConsoleCommand]
	public static void UnlockOne()
	{
		if (Singleton<AchievementManager>.Instance.GetSteamStatInt(STEAMSTATTYPE.MaxAscent, out var value))
		{
			Singleton<AchievementManager>.Instance.SetSteamStat(STEAMSTATTYPE.MaxAscent, value + 1);
		}
	}

	[ConsoleCommand]
	public static void LockAll()
	{
		Singleton<AchievementManager>.Instance.SetSteamStat(STEAMSTATTYPE.MaxAscent, 0);
	}
}
