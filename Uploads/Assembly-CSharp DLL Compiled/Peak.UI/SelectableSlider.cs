using Portningsbolaget;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;
using Zorro.ControllerSupport;

namespace Peak.UI;

public class SelectableSlider : MonoBehaviour, ISubmitHandler, IEventSystemHandler, ISelectHandler, IDeselectHandler
{
	public PlayerUI playerUI;

	private Color _defaultNameColor;

	private Slider _childSlider;

	private SelectableEvents _events;

	private KickButton _kickButton;

	private bool _init;

	private bool ChildIsSelected => (Object)(object)EventSystem.current.currentSelectedGameObject == (Object)(object)((Component)_childSlider).gameObject;

	public Selectable MySelectable => ((Component)this).GetComponent<Selectable>();

	public Slider ChildSlider => _childSlider;

	public KickButton KickButton => _kickButton;

	private void Update()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		MySelectable.interactable = (int)InputHandler.GetCurrentUsedInputScheme() > 0;
	}

	public void Init()
	{
		if (!_init)
		{
			_init = true;
			_childSlider = ((Component)this).GetComponentInChildren<Slider>(true);
			((UnityEvent<float>)(object)_childSlider.onValueChanged).AddListener((UnityAction<float>)EnsureReselected);
			_events = ExtensionMethods.GetOrAddComponent<SelectableEvents>(((Component)_childSlider).gameObject);
			_events.Submitted += SelectSelf;
			_kickButton = ((Component)this).GetComponentInChildren<KickButton>(true);
		}
	}

	private void SelectSelf(BaseEventData _)
	{
		MySelectable.Select();
	}

	private void EnsureReselected(float _)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if ((int)InputHandler.GetCurrentUsedInputScheme() != 0)
		{
			((Selectable)_childSlider).Select();
		}
	}

	public void OnSubmit(BaseEventData eventData)
	{
		((Selectable)_childSlider).Select();
	}

	public void OnSelect(BaseEventData eventData)
	{
	}

	public void OnDeselect(BaseEventData eventData)
	{
	}
}
