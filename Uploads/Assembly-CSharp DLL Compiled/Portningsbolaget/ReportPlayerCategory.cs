using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Portningsbolaget;

[DefaultExecutionOrder(-1)]
public class ReportPlayerCategory : MonoBehaviour
{
	[SerializeField]
	private TMP_Text m_label;

	[SerializeField]
	private Toggle m_toggle;

	[SerializeField]
	private int m_categoryId;

	[SerializeField]
	private ReportPlayerPopup m_playerReport;

	private string m_category = string.Empty;

	public Toggle CategoryToggle => m_toggle;

	public bool Picked => m_toggle.isOn;

	public string Category => m_category;

	public int CategoryID => m_categoryId;

	private void Awake()
	{
		m_category = m_label.text;
	}

	private void Start()
	{
		if ((Object)(object)m_playerReport == (Object)null)
		{
			Debug.LogError((object)("Missing ReportPlayerPopup in " + ((Object)((Component)this).gameObject).name));
		}
		if ((Object)(object)m_toggle != (Object)null)
		{
			((UnityEvent<bool>)(object)m_toggle.onValueChanged).AddListener((UnityAction<bool>)OnValueChanged);
		}
	}

	private void OnDestroy()
	{
		if ((Object)(object)m_toggle != (Object)null)
		{
			((UnityEvent<bool>)(object)m_toggle.onValueChanged).RemoveListener((UnityAction<bool>)OnValueChanged);
		}
	}

	public void OnValueChanged(bool value)
	{
		if (value && (Object)(object)m_playerReport != (Object)null)
		{
			m_playerReport.ResetCategories(CategoryID);
		}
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
