using System;
using Portningsbolaget.Platforms;
using TMPro;
using UnityEngine;

namespace Portningsbolaget;

[DefaultExecutionOrder(-1)]
public class ReportPlayerReasonField : MonoBehaviour
{
	[SerializeField]
	private TMP_Text m_label;

	[SerializeField]
	private ReportPlayerPopup m_playerReport;

	private TMP_InputField m_inputField;

	private bool m_isEditing;

	private void Start()
	{
		if ((Object)(object)m_playerReport == (Object)null)
		{
			Debug.LogError((object)("Missing ReportPlayerPopup in " + ((Object)((Component)this).gameObject).name));
		}
		m_inputField = ((Component)this).gameObject.GetComponent<TMP_InputField>();
		if ((Object)(object)m_inputField == (Object)null)
		{
			Debug.LogError((object)("Missing TMP_InputField in " + ((Object)((Component)this).gameObject).name));
			return;
		}
		TMP_Text component = ((Component)m_inputField.placeholder).GetComponent<TMP_Text>();
		if ((Object)(object)component != (Object)null)
		{
			component.text = LocalizedText.GetText("WRITEREPORTREASON");
		}
	}

	public void OpenDialog()
	{
		if (m_isEditing)
		{
			return;
		}
		m_isEditing = true;
		string text = LocalizedText.GetText("WRITEREPORTREASON");
		PlatformManager.Platform.OpenDialog(text, (DialogType)1, (Action<string, DialogueResult>)((string reason, DialogueResult result) =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Invalid comparison between Unknown and I4
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Invalid comparison between Unknown and I4
			m_isEditing = false;
			if ((int)result == 0)
			{
				Debug.Log((object)("Successfully got reason: " + reason));
				m_inputField.SetTextWithoutNotify(reason);
			}
			else if ((int)result == 1)
			{
				Debug.LogError((object)("Failed got reason: " + reason));
			}
			else if ((int)result == 2)
			{
				Debug.LogError((object)("Failed got reason: " + reason));
			}
		}));
	}
}
