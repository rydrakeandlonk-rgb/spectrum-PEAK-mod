using System;
using System.Collections.Generic;
using UnityEngine;
using Zorro.Core;

[CreateAssetMenu(fileName = "AscentData", menuName = "Scriptable Objects/AscentData")]
public class AscentData : SingletonAsset<AscentData>
{
	[Serializable]
	public class AscentInstanceData
	{
		public string title;

		public string titleReward;

		public string description;

		public Color color;

		public Sprite sashSprite;

		public string localizedTitle => LocalizedText.GetText(title);

		public string localizedReward => LocalizedText.GetText(titleReward);

		public string localizedDescription => LocalizedText.GetText(LocalizedText.GetDescriptionIndex(title));
	}

	public List<AscentInstanceData> ascents;

	public void AddAllToCSV()
	{
		for (int i = 0; i < ascents.Count; i++)
		{
			LocalizedText.AppendCSVLine(ascents[i].title.ToUpperInvariant() + "," + ascents[i].title.ToUpperInvariant() + ",,,,,,,,,,,,,ENDLINE", "Localization/Unlocalized_Text", "Assets/Resources/Localization/Unlocalized_Text.csv");
		}
		for (int j = 0; j < ascents.Count; j++)
		{
			LocalizedText.AppendCSVLine(ascents[j].titleReward.ToUpperInvariant() + "," + ascents[j].titleReward.ToUpperInvariant() + ",,,,,,,,,,,,,ENDLINE", "Localization/Unlocalized_Text", "Assets/Resources/Localization/Unlocalized_Text.csv");
		}
		for (int k = 0; k < ascents.Count; k++)
		{
			LocalizedText.AppendCSVLine("DESC_" + ascents[k].title.ToUpperInvariant() + "," + ascents[k].description.ToUpperInvariant() + ",,,,,,,,,,,,,ENDLINE", "Localization/Unlocalized_Text", "Assets/Resources/Localization/Unlocalized_Text.csv");
		}
	}
}
