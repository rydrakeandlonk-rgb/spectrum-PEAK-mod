using UnityEngine;
using UnityEngine.EventSystems;

public class CustomOptionTooltip : MonoBehaviour, ISelectHandler, IEventSystemHandler, IPointerEnterHandler, IDeselectHandler, IPointerExitHandler, IPointerClickHandler
{
	public LocalizedText text;

	public string[] index;

	public int option;

	public void OnEnable()
	{
		text.SetText("");
	}

	public void ShowTooltip()
	{
		text.SetTextLocalized(index[Mathf.Clamp(option, 0, index.Length - 1)]);
		((Component)text).gameObject.SetActive(true);
	}

	private void HideTooltip()
	{
		((Component)text).gameObject.SetActive(false);
	}

	public void OnSelect(BaseEventData eventData)
	{
		ShowTooltip();
	}

	public void OnDeselect(BaseEventData eventData)
	{
		HideTooltip();
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		ShowTooltip();
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		HideTooltip();
	}

	public void OnPointerClick(PointerEventData data)
	{
		ShowTooltip();
	}
}
