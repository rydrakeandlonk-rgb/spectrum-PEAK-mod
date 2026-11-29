using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Peak.UI;

public class SelectableEvents : MonoBehaviour, ISubmitHandler, IEventSystemHandler
{
	public event Action<BaseEventData> Submitted;

	public void OnSubmit(BaseEventData eventData)
	{
		Submitted?.Invoke(eventData);
	}
}
