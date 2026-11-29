using UnityEngine;
using UnityEngine.EventSystems;

public class CustomOptionBase : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler
{
	public SFX_Instance sfxClick;

	public SFX_Instance sfxHover;

	public virtual void OnClick()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		SFX_Player.instance.PlaySFX(sfxClick, ((Component)this).transform.position);
	}

	public void OnPointerEnter(PointerEventData pointerEventData)
	{
		Hover();
	}

	public void Hover()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		SFX_Player.instance.PlaySFX(sfxHover, ((Component)this).transform.position);
	}

	public virtual void RestoreDefault()
	{
	}
}
