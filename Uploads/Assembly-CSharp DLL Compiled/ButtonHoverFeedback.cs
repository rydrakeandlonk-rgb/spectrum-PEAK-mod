using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

public class ButtonHoverFeedback : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	private float scale = 1f;

	private float vel;

	private float targetScale = 1f;

	private void Start()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		Button component = ((Component)this).GetComponent<Button>();
		if (component != null)
		{
			((UnityEvent)component.onClick).AddListener((UnityAction)OnClick);
		}
	}

	private void OnClick()
	{
		vel += 15f;
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		targetScale = 1.15f;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		targetScale = 1f;
	}

	private void OnEnable()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).transform.localScale = Vector3.one;
		scale = 1f;
		vel = 0f;
		targetScale = 1f;
	}

	private void Update()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		vel = FRILerp.Lerp(vel, (targetScale - scale) * 25f, 20f);
		scale += vel * Time.deltaTime;
		((Component)this).transform.localScale = Vector3.one * scale;
	}
}
