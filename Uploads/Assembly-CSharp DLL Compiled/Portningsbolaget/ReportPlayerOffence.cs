using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Portningsbolaget;

[DefaultExecutionOrder(-1)]
public class ReportPlayerOffence : MonoBehaviour
{
	[SerializeField]
	private TMP_Text m_label;

	[SerializeField]
	private Toggle m_toggle;

	private string m_offence = string.Empty;

	public bool Picked => m_toggle.isOn;

	public string Offence => m_offence;

	private void Awake()
	{
		m_offence = m_label.text;
	}

	public void Select()
	{
		((Selectable)m_toggle).Select();
	}

	public void ResetPicked()
	{
		m_toggle.isOn = false;
	}
}
