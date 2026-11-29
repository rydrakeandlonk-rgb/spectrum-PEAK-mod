using System;
using System.Collections;
using Photon.Pun;
using Photon.Realtime;
using Portningsbolaget.Platforms;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Zorro.ControllerSupport;
using Zorro.UI.Modal;

namespace Portningsbolaget;

public class PlayerUI : Selectable
{
	[Header("Visuals")]
	public Image playerAvatar;

	public PlayerUiPlatformIcon platformIcon;

	public PlayerUiBackground background;

	[Header("Buttons")]
	public PlayerUiSlider voiceSlider;

	public PlayerUiButton muteButton;

	public PlayerUiButton kickButton;

	public PlayerUiButton xboxButton;

	public PlayerUiButton blockButton;

	public PlayerUiButton reportButton;

	public PlayerUiButton actionButton;

	public bool useActionButton = true;

	public bool focusOnSelection = true;

	private bool m_initialized;

	private bool m_initializing;

	private bool loadedSprite;

	private bool loadingSprite;

	private bool m_selected;

	private bool m_interactive;

	private bool m_modalOpened;

	private Player m_player;

	private GameObject m_selectionTarget;

	private MenuWindow m_modal;

	public bool Initialized => m_initialized;

	public bool Selected => m_selected;

	public bool Interactive => m_interactive;

	public Button NextNavButton => null;

	protected override void Awake()
	{
		((Selectable)this).Awake();
	}

	protected override void Start()
	{
		if (Application.isPlaying)
		{
			m_modal = GUIManager.instance.pauseMenuMainPage.confirmWindow;
		}
	}

	public void Initialize(Player player)
	{
		if (m_player == null || player.ActorNumber != m_player.ActorNumber)
		{
			ResetInitialised();
			m_initializing = true;
			m_player = player;
			_ = m_player.IsLocal;
			loadedSprite = false;
			if (!loadedSprite && !loadingSprite)
			{
				LoadPlayerSprite();
			}
			SetInitialised();
		}
	}

	private void SetInitialised()
	{
		m_initializing = false;
		m_initialized = true;
		PlayerUIHandler.TryAddPlayerUI(this);
	}

	private void ResetInitialised()
	{
		m_initialized = false;
		m_initializing = false;
		loadingSprite = false;
		loadedSprite = false;
		((Behaviour)playerAvatar).enabled = false;
		PlayerUiButton playerUiButton = muteButton;
		if (playerUiButton != null)
		{
			((Component)playerUiButton).gameObject.SetActive(false);
		}
		PlayerUiButton playerUiButton2 = blockButton;
		if (playerUiButton2 != null)
		{
			((Component)((Component)playerUiButton2).transform.parent).gameObject.SetActive(false);
		}
		PlayerUIHandler.TryRemovePlayerUI(this);
	}

	private IEnumerator SetupPlatformFeatures()
	{
		yield return null;
	}

	protected override void OnDisable()
	{
		((Selectable)this).OnDisable();
	}

	protected override void OnDestroy()
	{
		ResetInitialised();
		((UIBehaviour)this).OnDestroy();
	}

	public void UpdateCell()
	{
		if (!loadedSprite && !loadingSprite)
		{
			LoadPlayerSprite();
		}
		if (m_selected && !m_modal.isOpen && !Modal.IsOpen)
		{
			GameObject currentSelectedGameObject = EventSystem.current.currentSelectedGameObject;
			if ((Object)(object)currentSelectedGameObject != (Object)(object)((Component)this).gameObject && (Object)(object)m_selectionTarget != (Object)null && (Object)(object)currentSelectedGameObject != (Object)(object)m_selectionTarget)
			{
				ResetFocus();
			}
		}
		try
		{
			if (!((Component)this).gameObject.activeSelf || !m_selected || m_modal.isOpen || Modal.IsOpen)
			{
				return;
			}
		}
		catch
		{
			return;
		}
		Gamepad current = Gamepad.current;
		if (current != null && m_interactive)
		{
			if (current.buttonNorth.wasPressedThisFrame)
			{
				KickClicked();
			}
			if (current.buttonSouth.wasPressedThisFrame)
			{
				MuteClicked();
			}
			if (current.leftShoulder.wasPressedThisFrame)
			{
				voiceSlider?.DecreaseVolume();
				UpdateButtonLabels();
			}
			if (current.rightShoulder.wasPressedThisFrame)
			{
				voiceSlider?.IncreaseVolume();
				UpdateButtonLabels();
			}
			m_modalOpened = m_modal.isOpen || Modal.IsOpen;
		}
	}

	public void MuteClicked()
	{
		if (!m_modalOpened)
		{
			Player player = m_player;
			Debug.Log((object)("Toggle Mute Player: " + ((player != null) ? player.NickName : null)));
			voiceSlider?.ToggleMute();
			UpdateButtonLabels();
		}
	}

	public void KickClicked()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		if (PhotonNetwork.IsMasterClient)
		{
			GUIManager.instance.pauseMenuMainPage.OpenKickConfirmWindow(m_player.NickName, out var ok, out var cancel);
			((UnityEvent)ok.onClick).AddListener((UnityAction)KickPlayer);
			((UnityEvent)cancel.onClick).AddListener((UnityAction)Focus);
		}
	}

	private void KickPlayer()
	{
		if (PhotonNetwork.IsMasterClient)
		{
			Player player = m_player;
			Debug.Log((object)("Kicking Player: " + ((player != null) ? player.NickName : null)));
			PlayerHandler.Kick(m_player.ActorNumber);
		}
	}

	private void LoadPlayerSprite()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		loadingSprite = true;
		PlatformFamily platformFamily = PlatformManager.Platform.PlatformFamily;
		if ((Enum.TryParse<PlatformFamily>((string)m_player.CustomProperties[(object)"PlatformFamily"], out PlatformFamily result) ? result : platformFamily) == platformFamily)
		{
			if (ulong.TryParse((string)m_player.CustomProperties[(object)"UserID"], out var result2))
			{
				PlatformManager.Platform.GetAvatarAsync(result2, (Action<Texture2D>)((Texture2D texture2D) =>
				{
					//IL_0022: Unknown result type (might be due to invalid IL or missing references)
					//IL_0031: Unknown result type (might be due to invalid IL or missing references)
					if ((Object)(object)texture2D != (Object)null)
					{
						Sprite sprite = Sprite.Create(texture2D, new Rect(0f, 0f, (float)((Texture)texture2D).width, (float)((Texture)texture2D).height), new Vector2(0.5f, 0.5f));
						playerAvatar.sprite = sprite;
						FlipSpriteImage();
					}
					((Behaviour)playerAvatar).enabled = true;
					loadedSprite = true;
					loadingSprite = false;
				}));
			}
			else
			{
				((Behaviour)playerAvatar).enabled = true;
				loadingSprite = false;
			}
		}
		else
		{
			((Behaviour)playerAvatar).enabled = true;
		}
	}

	private void FlipSpriteImage()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		RectTransform val = (RectTransform)((Component)playerAvatar).transform;
		Vector3 localScale = ((Transform)val).localScale;
		localScale.y = 0f - Mathf.Abs(localScale.y);
		((Transform)val).localScale = localScale;
	}

	public void SetSelectOnDown(Selectable target)
	{
	}

	public void SetSelectOnUp(Selectable target)
	{
	}

	public void SetSelectOnRight(Selectable target)
	{
	}

	public void SetSelectOnLeft(Selectable target)
	{
	}

	public void SetSelectionTarget(Selectable target)
	{
		m_selectionTarget = ((target != null) ? ((Component)target).gameObject : null);
	}

	public override void OnSelect(BaseEventData eventData)
	{
		((Selectable)this).OnSelect(eventData);
	}

	public override void OnDeselect(BaseEventData eventData)
	{
		((Selectable)this).OnDeselect(eventData);
	}

	public void ResetFocus()
	{
	}

	public void Focus()
	{
		((Selectable)this).Select();
		if (!focusOnSelection)
		{
			Refocus();
		}
	}

	public void Refocus()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected Obj, but got Unknown
		((Selectable)this).OnSelect(new BaseEventData(EventSystem.current));
		if (!focusOnSelection)
		{
			SetFocused();
		}
	}

	private void SetFocused()
	{
	}

	private void SetInteractive(bool interactive)
	{
	}

	public void UpdateButtonLabels()
	{
		if ((Object)(object)muteButton != (Object)null && (Object)(object)voiceSlider != (Object)null)
		{
			string label = ((voiceSlider.slider.value > 0f) ? LocalizedText.GetText("MUTE") : LocalizedText.GetText("UNMUTE"));
			muteButton.SetLabel(label);
		}
	}

	private void UpdateButtonStates()
	{
		bool interactable = m_selected && m_interactive;
		voiceSlider?.SetInteractable(interactable);
		muteButton?.SetInteractable(interactable);
		kickButton?.SetInteractable(interactable);
	}

	private void UpdateButtonGlyphs()
	{
		voiceSlider?.UpdateGlyph();
		muteButton?.UpdateGlyph();
		kickButton?.UpdateGlyph();
	}

	private void UpdateVisuals()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)InputHandler.GetCurrentUsedInputScheme() != 1)
		{
			PlayerUiBackground playerUiBackground = background;
			if (playerUiBackground != null)
			{
				((Component)playerUiBackground).gameObject.SetActive(false);
			}
			if ((Object)(object)((Selectable)this).targetGraphic != (Object)null)
			{
				((Behaviour)((Selectable)this).targetGraphic).enabled = false;
			}
		}
		else
		{
			if ((Object)(object)background != (Object)null)
			{
				background.SetState(m_selected, m_interactive);
				((Component)background).gameObject.SetActive(true);
			}
			if ((Object)(object)((Selectable)this).targetGraphic != (Object)null)
			{
				((Behaviour)((Selectable)this).targetGraphic).enabled = m_selected;
			}
		}
	}
}
