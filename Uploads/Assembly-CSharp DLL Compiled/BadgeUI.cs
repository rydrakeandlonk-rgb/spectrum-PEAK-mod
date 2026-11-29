using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BadgeUI : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
	public BadgeManager manager;

	public RawImage icon;

	public RawImage blank;

	public BadgeData data;

	public CanvasGroup canvasGroup;

	[HideInInspector]
	public bool onEndScreen;

	public void Init(BadgeData data, bool onEndScreen = false)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		this.data = data;
		if (Object.op_Implicit((Object)(object)data))
		{
			this.onEndScreen = onEndScreen;
			((Component)this).gameObject.SetActive(true);
			icon.texture = data.icon;
			((Graphic)icon).color = new Color(1f, 1f, 1f, (float)((!data.IsLocked || onEndScreen) ? 1 : 0));
			((Behaviour)icon).enabled = true;
			((Behaviour)blank).enabled = false;
		}
		else
		{
			((Component)this).gameObject.SetActive(false);
		}
	}

	public void Hover()
	{
		manager.selectedBadge = this;
	}

	public void Dehover()
	{
		if ((Object)(object)manager.selectedBadge == (Object)(object)this)
		{
			manager.selectedBadge = null;
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		Hover();
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		Dehover();
	}

	public void OnSelect(BaseEventData eventData)
	{
		Hover();
	}

	public void OnDeselect(BaseEventData eventData)
	{
		Dehover();
	}
}
