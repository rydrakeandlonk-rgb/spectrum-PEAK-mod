using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

public class NicksButtonSFX : MonoBehaviour, ISelectHandler, IEventSystemHandler, IPointerEnterHandler
{
	public SFX_Instance sfxClick;

	public SFX_Instance sfxHover;

	public Button button;

	private void Start()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		((UnityEvent)button.onClick).AddListener((UnityAction)OnClick);
	}

	private void OnClick()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		SFX_Player.instance.PlaySFX(sfxClick, ((Component)this).transform.position);
	}

	public void OnPointerEnter(PointerEventData pointerEventData)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		SFX_Player.instance.PlaySFX(sfxHover, ((Component)this).transform.position);
	}

	public void OnSelect(BaseEventData eventData)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		SFX_Player.instance.PlaySFX(sfxHover, ((Component)this).transform.position);
	}
}
