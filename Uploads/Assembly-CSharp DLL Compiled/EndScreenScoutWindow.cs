using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EndScreenScoutWindow : MonoBehaviour
{
	public TMP_Text scoutName;

	public TMP_Text altitude;

	public float panelAlpha = 0.25f;

	public Image panel;

	public void Init(Character character)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)character != (Object)null)
		{
			Init(character.IsLocal, character.characterName, character.refs.customization.PlayerColor);
		}
	}

	public void Init(bool isLocal, string characterName, Color scoutColor)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (isLocal)
		{
			scoutName.fontStyle = (FontStyles)4;
		}
		scoutName.text = characterName;
		Color color = scoutColor;
		color.a = panelAlpha;
		((Graphic)panel).color = color;
		altitude.text = "0m";
	}

	public void UpdateAltitude(int m)
	{
		altitude.text = m + "m";
	}
}
