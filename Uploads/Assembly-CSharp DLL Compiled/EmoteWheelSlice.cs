using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class EmoteWheelSlice : UIWheelSlice, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	private EmoteWheel emoteWheel;

	private EmoteWheelData emoteData;

	public Image image;

	public void Init(EmoteWheelData data, EmoteWheel wheel)
	{
		emoteWheel = wheel;
		emoteData = data;
		if ((Object)(object)data == (Object)null)
		{
			((Behaviour)image).enabled = false;
			((Selectable)button).interactable = false;
		}
		else
		{
			((Behaviour)image).enabled = true;
			image.sprite = data.emoteSprite;
			((Selectable)button).interactable = true;
		}
	}

	private void Update()
	{
		if ((Object)(object)emoteData != (Object)null && emoteData.requireGrounded)
		{
			((Selectable)button).interactable = Character.localCharacter.data.isGrounded;
		}
	}

	public void Hover()
	{
		if (((Selectable)button).interactable)
		{
			emoteWheel.Hover(emoteData);
		}
	}

	public void Dehover()
	{
		if (((Selectable)button).interactable)
		{
			emoteWheel.Dehover(emoteData);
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
}
