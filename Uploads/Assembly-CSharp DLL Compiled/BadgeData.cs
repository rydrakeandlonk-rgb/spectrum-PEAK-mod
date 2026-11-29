using UnityEngine;
using Zorro.Core;

[CreateAssetMenu(fileName = "BadgeData", menuName = "Scriptable Objects/BadgeData")]
public class BadgeData : ScriptableObject
{
	public Texture icon;

	public string displayName;

	public string description;

	public ACHIEVEMENTTYPE linkedAchievement;

	public bool secret;

	public bool testLocked;

	public int visualID;

	public bool IsLocked => !Singleton<AchievementManager>.Instance.IsAchievementUnlocked(linkedAchievement);

	public void AddToCSV()
	{
		string line = "NAME_" + displayName.ToUpperInvariant() + "," + displayName.ToUpperInvariant() + " BADGE,,,,,,,,,,,,,ENDLINE";
		string line2 = "DESC_" + displayName.ToUpperInvariant() + ",\"" + description + "\",,,,,,,,,,,,,,ENDLINE";
		LocalizedText.AppendCSVLine(line, "Localization/Unlocalized_Text", "Assets/Resources/Localization/Unlocalized_Text.csv");
		LocalizedText.AppendCSVLine(line2, "Localization/Unlocalized_Text", "Assets/Resources/Localization/Unlocalized_Text.csv");
	}
}
