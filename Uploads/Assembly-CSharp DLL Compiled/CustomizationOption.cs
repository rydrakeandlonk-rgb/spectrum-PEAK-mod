using UnityEngine;
using Zorro.Core;

[CreateAssetMenu(fileName = "CustomizationOption", menuName = "Scriptable Objects/CustomizationOption")]
public class CustomizationOption : ScriptableObject
{
	public enum CUSTOMREQUIREMENT
	{
		None,
		Goat,
		Crown
	}

	public Customization.Type type;

	public Texture texture;

	public ACHIEVEMENTTYPE requiredAchievement;

	public STEAMSTATTYPE requiredSteamStat;

	public int requiredSteamStatValue = 1;

	public bool requiresAscent;

	public int requiredAscent;

	public CUSTOMREQUIREMENT customRequirement;

	public bool isBlank;

	public bool testLocked;

	public bool drawUnderEye;

	public bool isThirdEye;

	[ColorUsage(true, false)]
	public Color color;

	public Mesh fitMesh;

	public Material fitMaterial;

	public Material fitMaterialShoes;

	public Material fitMaterialOverridePants;

	public Material fitMaterialOverrideHat;

	public bool isSkirt;

	public bool noPants;

	public bool overrideHat;

	public int overrideHatIndex;

	public bool requiresSteamStat => requiredSteamStat != STEAMSTATTYPE.NONE;

	private bool IsAccessory => type == Customization.Type.Accessory;

	private bool IsSkin => type == Customization.Type.Skin;

	private bool IsFit => type == Customization.Type.Fit;

	public Material fitPantsMaterial
	{
		get
		{
			if ((Object)(object)fitMaterialOverridePants != (Object)null)
			{
				return fitMaterialOverridePants;
			}
			return fitMaterial;
		}
	}

	public Material fitHatMaterial
	{
		get
		{
			if ((Object)(object)fitMaterialOverrideHat != (Object)null)
			{
				return fitMaterialOverrideHat;
			}
			return fitMaterial;
		}
	}

	public bool IsLocked
	{
		get
		{
			if (requiresAscent)
			{
				return Singleton<AchievementManager>.Instance.GetMaxAscent() < requiredAscent;
			}
			if (requiredAchievement == ACHIEVEMENTTYPE.NONE && customRequirement == CUSTOMREQUIREMENT.None)
			{
				return false;
			}
			if (customRequirement == CUSTOMREQUIREMENT.Goat)
			{
				return Singleton<AchievementManager>.Instance.GetMaxAscent() < 8;
			}
			if (customRequirement == CUSTOMREQUIREMENT.Crown)
			{
				return !Singleton<AchievementManager>.Instance.AllBaseAchievementsUnlocked();
			}
			return !Singleton<AchievementManager>.Instance.IsAchievementUnlocked(requiredAchievement);
		}
	}
}
