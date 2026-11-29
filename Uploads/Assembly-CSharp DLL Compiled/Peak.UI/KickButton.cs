using Peak.Network;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Peak.UI;

public class KickButton : MonoBehaviour
{
	private bool _init;

	private Button _button;

	private AudioLevelSlider _slider;

	public Button MyButton => _button;

	public void Init()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		if (!_init)
		{
			_button = ((Component)this).GetComponent<Button>();
			((UnityEvent)_button.onClick).AddListener((UnityAction)OpenKickMenu);
			_slider = ((Component)this).GetComponentInParent<AudioLevelSlider>();
			SetInteractable();
		}
	}

	private void OnDestroy()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		if ((Object)(object)_button != (Object)null)
		{
			((UnityEvent)_button.onClick).RemoveListener((UnityAction)Kick);
		}
	}

	private void Update()
	{
		if (!_init)
		{
			Init();
		}
		SetInteractable();
	}

	private void SetInteractable()
	{
		if (!PlayerHandler.TryGetPlayer(_slider.player.ActorNumber, out var _))
		{
			((Component)_slider).gameObject.SetActive(false);
			return;
		}
		bool isHost = NetCode.Session.IsHost;
		((Selectable)_button).interactable = isHost;
		((Component)_button).gameObject.SetActive(isHost);
	}

	private void OpenKickMenu()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		GUIManager.instance.pauseMenuMainPage.OpenKickConfirmWindow(_slider.player.NickName, out var ok, out var _);
		((UnityEvent)ok.onClick).AddListener((UnityAction)Kick);
	}

	private void Kick()
	{
		PlayerHandler.Kick(_slider.player.ActorNumber);
	}
}
