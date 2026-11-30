using Photon.Pun;
using UnityEngine;
using UnityEngine.InputSystem;
using Zorro.UI;
using Zorro.UI.Modal;

public class PauseMenuHandler : UIPageHandler
{
	public InputActionReference backButton;

	private MenuWindow m_confirmWindow;

	protected override void Start()
	{
		((UIPageHandler)this).Start();
		m_confirmWindow = GUIManager.instance.pauseMenuMainPage.confirmWindow;
	}

	private void OnEnable()
	{
		if (PhotonNetwork.OfflineMode)
		{
			Time.timeScale = 0f;
		}
		InputActionReference val = backButton;
		if (val != null)
		{
			InputAction action = val.action;
			if (action != null)
			{
				action.Enable();
			}
		}
		if (!(base.currentPage is PauseMenuMainPage))
		{
			((UIPageHandler)this).TransistionToPage<PauseMenuMainPage>();
			return;
		}
		((Component)base.currentPage).gameObject.SetActive(true);
		((PageBase)base.currentPage).OnPageEnter();
	}

	private void OnDisable()
	{
		if (PhotonNetwork.OfflineMode)
		{
			Time.timeScale = GameUtils.GetTimeScale();
		}
	}

	private void Update()
	{
		if (Object.op_Implicit((Object)(object)Character.localCharacter) && (Character.localCharacter.input.pauseWasPressed || backButton.action.WasPressedThisFrame()))
		{
			UIPage currentPage = base.currentPage;
			IHaveParentPage val = (IHaveParentPage)(object)((currentPage is IHaveParentPage) ? currentPage : null);
			if (val != null)
			{
				var (val2, val3) = val.GetParentPage();
				((UIPageHandler)this).TransistionToPage(val2, val3);
			}
			else if (m_confirmWindow.isOpen || Modal.IsOpen)
			{
				m_confirmWindow.Close();
				Modal.CloseModal();
			}
			else if (!PreventUnpause.UnpausePreventionActive)
			{
				((Component)this).gameObject.SetActive(false);
			}
			Character.localCharacter.input.pauseWasPressed = false;
		}
	}
}
