using TMPro;
using UnityEngine;

public class UI_Interaction : MonoBehaviour
{
	private TextMeshProUGUI text;

	private IInteractible current;

	private void Start()
	{
		text = ((Component)this).GetComponentInChildren<TextMeshProUGUI>();
	}

	private void Update()
	{
		OnChange();
	}

	private void OnChange()
	{
		current = Interaction.instance.currentHovered;
		if (current != null)
		{
			((TMP_Text)text).text = current.GetInteractionText();
		}
		else
		{
			((TMP_Text)text).text = "";
		}
	}
}
