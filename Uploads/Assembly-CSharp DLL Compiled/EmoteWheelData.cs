using UnityEngine;

[CreateAssetMenu(fileName = "EmoteWheelData", menuName = "Scriptable Objects/EmoteWheelData")]
public class EmoteWheelData : ScriptableObject
{
	public string emoteName;

	public Sprite emoteSprite;

	public string anim;

	public bool requireGrounded;

	public void AddNameToCSV()
	{
		LocalizedText.AppendCSVLine(emoteName.ToUpperInvariant() + "," + emoteName.ToLowerInvariant() + ",,,,,,,,,,,,,ENDLINE", "Localization/Unlocalized_Text", "Assets/Resources/Localization/Unlocalized_Text.csv");
	}
}
