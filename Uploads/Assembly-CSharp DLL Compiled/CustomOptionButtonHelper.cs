using UnityEngine;
using UnityEngine.EventSystems;

public class CustomOptionButtonHelper : MonoBehaviour, ISelectHandler, IEventSystemHandler
{
	public CustomOptionBase option;

	public void OnSelect(BaseEventData eventData)
	{
		option.Hover();
	}
}
