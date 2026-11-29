using System;
using System.Collections;
using System.Text;
using Portningsbolaget.Platforms;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Zorro.UI.Modal;

namespace Portningsbolaget;

public class ReportPlayerPopup : MonoBehaviour
{
	private static ReportPlayerPopup s_instance;

	[SerializeField]
	private TMP_Text m_header;

	[SerializeField]
	private TMP_InputField m_offenderField;

	[SerializeField]
	private TMP_InputField m_textField;

	[SerializeField]
	private Button m_closeButton;

	[SerializeField]
	private Button m_writeButton;

	[SerializeField]
	private Button m_sendButton;

	[SerializeField]
	private GameObject m_overlay;

	[SerializeField]
	private GameObject m_popupPanel;

	[SerializeField]
	private GameObject m_togglePanel;

	[SerializeField]
	private InputActionReference m_close;

	private PlayerUI m_focusOnClose;

	private bool m_assignedPlayer;

	private string m_playerName = string.Empty;

	private string m_playerAccountId = string.Empty;

	private string m_playerProductUserID = string.Empty;

	private string m_playerPlatform = string.Empty;

	private bool m_assignedOffender;

	private string m_offenderAccountId = string.Empty;

	private string m_offenderProductUserID = string.Empty;

	private string m_offenderPlatform = string.Empty;

	private string m_offenderName = string.Empty;

	private ReportPlayerCategory[] m_categories;

	public static ReportPlayerPopup Instance => s_instance;

	public bool IsVisible => m_popupPanel.activeSelf;

	public GameObject FirstToSelect => ((Component)m_categories[1]).gameObject;

	public event Action OnReport;

	private void Awake()
	{
		((Component)this).gameObject.SetActive(false);
	}

	private void Start()
	{
		Show(visible: false);
	}

	private void OnDisable()
	{
		Show(visible: false);
	}

	public void Toggle()
	{
		Show(!IsVisible);
	}

	public void ToggleDelayed(float delay = 0f)
	{
		((MonoBehaviour)this).StartCoroutine(ShowDelayedRoutine(!IsVisible, delay));
	}

	public void ShowDelayed(bool visible, float delay = 0f)
	{
		if (IsVisible != visible)
		{
			((MonoBehaviour)this).StartCoroutine(ShowDelayedRoutine(visible, delay));
		}
	}

	private IEnumerator ShowDelayedRoutine(bool visible, float delay = 0f)
	{
		if (delay == 0f)
		{
			yield return null;
		}
		else
		{
			yield return (object)new WaitForSeconds(delay);
		}
		Show(visible);
	}

	private void Show(bool visible)
	{
		if (IsVisible == visible)
		{
			return;
		}
		Debug.Log((object)((visible ? "Showing" : "Hiding") + " Report Popup"));
		if (!m_assignedPlayer || !m_assignedOffender)
		{
			Debug.LogError((object)"Missing Player/Offender Info: Aborting Popup");
			return;
		}
		m_overlay.SetActive(visible);
		m_popupPanel.SetActive(visible);
		if (visible)
		{
			SelectFirst();
			return;
		}
		ResetInfo();
		m_focusOnClose?.Focus();
		m_focusOnClose = null;
	}

	public void AssignPlayer(string nickname, string accountId, string productUserId, string platform)
	{
		if (string.IsNullOrEmpty(nickname) || string.IsNullOrEmpty(accountId) || string.IsNullOrEmpty(productUserId) || string.IsNullOrEmpty(platform))
		{
			Debug.LogError((object)("Invalid Player Info: " + nickname + " " + accountId + " " + productUserId + " " + platform));
			m_assignedPlayer = false;
		}
		else
		{
			m_playerName = nickname;
			m_playerAccountId = accountId;
			m_playerProductUserID = productUserId;
			m_playerPlatform = platform;
			m_assignedPlayer = true;
		}
	}

	public void AssignOffender(string nickname, string accountId, string productUserId, string platform)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(nickname) || string.IsNullOrEmpty(accountId) || string.IsNullOrEmpty(productUserId) || string.IsNullOrEmpty(platform))
		{
			Debug.LogError((object)("Invalid Offender Info: " + nickname + " " + accountId + " " + productUserId + " " + platform));
			m_assignedOffender = false;
			return;
		}
		m_offenderName = nickname;
		if (((object)PlatformManager.Platform.PlatformFamily/*cast due to constrained. prefix*/).ToString() == m_offenderPlatform)
		{
			m_offenderField.text = nickname;
		}
		else
		{
			PlatformManager.Platform.FilterProfanity(nickname, (Action<string>)((string result) =>
			{
				m_offenderField.text = result;
			}));
		}
		m_offenderAccountId = accountId;
		m_offenderProductUserID = productUserId;
		m_offenderPlatform = platform;
		m_assignedOffender = true;
	}

	private void ResetInfo()
	{
		m_offenderName = string.Empty;
		m_offenderField.text = string.Empty;
		m_textField.text = string.Empty;
		m_offenderAccountId = string.Empty;
		m_offenderPlatform = string.Empty;
		m_assignedOffender = false;
		ResetCategories();
	}

	public void ResetCategories(int exclude = -1)
	{
		for (int i = 0; i < m_categories.Length; i++)
		{
			if (m_categories[i].CategoryID != exclude)
			{
				m_categories[i].ResetPicked();
			}
		}
	}

	private void WriteReport()
	{
		PlatformManager.Platform.OpenDialog("Reason", (DialogType)1, (Action<string, DialogueResult>)((string text, DialogueResult result) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			if ((int)result == 0)
			{
				m_textField.text = text;
				((Selectable)m_sendButton).Select();
			}
			else
			{
				((Selectable)m_writeButton).Select();
			}
		}));
	}

	private void SendReport()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected Obj, but got Unknown
		string title = LocalizedText.GetText("REPORTPLAYERNAME");
		string body = LocalizedText.GetText("REPORTCONFIRM");
		string yes = LocalizedText.GetText("YES");
		string cancel = LocalizedText.GetText("CANCEL");
		if (((object)PlatformManager.Platform.PlatformFamily/*cast due to constrained. prefix*/).ToString() == m_offenderPlatform)
		{
			title = title.Replace("#", m_offenderName);
			Modal.OpenYesNoModal((HeaderModalOption)new DefaultHeaderModalOption(title, body), cancel, yes, (Action)((Selectable)m_sendButton).Select, (Action)OnReportPlayer, (Action)null);
			return;
		}
		PlatformManager.Platform.FilterProfanity(m_offenderName, (Action<string>)((string result) =>
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Expected Obj, but got Unknown
			title = title.Replace("#", result);
			Modal.OpenYesNoModal((HeaderModalOption)new DefaultHeaderModalOption(title, body), cancel, yes, (Action)((Selectable)m_sendButton).Select, (Action)OnReportPlayer, (Action)null);
		}));
	}

	private void OnReportPlayer()
	{
		ReportPlayerCategory selectedCategory = GetSelectedCategory();
		string text = m_textField.text;
		if (!m_assignedPlayer || !m_assignedOffender || (Object)(object)selectedCategory == (Object)null)
		{
			Debug.LogError((object)"Invalid Report Form");
			ShowInvalidReportModal();
			return;
		}
		DateTime now = DateTime.Now;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Player:");
		stringBuilder.AppendLine("Nickname: " + m_playerName);
		stringBuilder.AppendLine("Account:  " + m_playerAccountId);
		stringBuilder.AppendLine("ProductUserID:  " + m_playerProductUserID);
		stringBuilder.AppendLine("Platform: " + m_playerPlatform);
		stringBuilder.AppendLine("Offender:");
		stringBuilder.AppendLine("OffenderName: " + m_offenderName);
		stringBuilder.AppendLine("Nickname: " + m_offenderField.text);
		stringBuilder.AppendLine("Account:  " + m_offenderAccountId);
		stringBuilder.AppendLine("ProductUserID:  " + m_offenderProductUserID);
		stringBuilder.AppendLine("Platform: " + m_offenderPlatform);
		stringBuilder.AppendLine($"DateTime: {now:HH:mm dd-MM-yyyy}");
		stringBuilder.AppendLine("Offence Category: " + selectedCategory.Category);
		stringBuilder.AppendLine("Reason: " + text);
		Debug.Log((object)("Reported " + m_offenderField.text));
		UserManager.ReportPlayer(m_playerProductUserID, m_offenderProductUserID, selectedCategory.CategoryID, text);
		OnReport?.Invoke();
		Show(visible: false);
	}

	private ReportPlayerCategory GetSelectedCategory()
	{
		for (int i = 0; i < m_categories.Length; i++)
		{
			ReportPlayerCategory reportPlayerCategory = m_categories[i];
			if (reportPlayerCategory.Picked)
			{
				return reportPlayerCategory;
			}
		}
		return null;
	}

	private void ShowInvalidReportModal()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected Obj, but got Unknown
		string text = LocalizedText.GetText("REPORTFORMINVALID");
		string text2 = LocalizedText.GetText("REPORTINVALID");
		ModalButtonsOption val = new ModalButtonsOption(new Option[1]
		{
			new Option(LocalizedText.GetText("OK"), (Action)((Selectable)m_sendButton).Select)
		});
		Modal.OpenModal((HeaderModalOption)new DefaultHeaderModalOption(text, text2), (ModalContentOption)(object)val, (Action)null);
	}

	public void SelectFirst()
	{
		if (IsVisible && m_categories.Length > 1)
		{
			m_categories[1].Select();
		}
	}

	public void SetOnCloseFocusTarget(PlayerUI target)
	{
		m_focusOnClose = target;
	}
}
