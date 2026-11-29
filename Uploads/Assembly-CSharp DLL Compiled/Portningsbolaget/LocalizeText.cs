using System;
using TMPro;
using UnityEngine;

namespace Portningsbolaget;

public class LocalizeText : MonoBehaviour
{
	[SerializeField]
	private string LocalizationKey = string.Empty;

	[SerializeField]
	private TMP_Text m_label;

	private void Awake()
	{
		if (!string.IsNullOrEmpty(LocalizationKey))
		{
			LocalizedText.OnLangugageChanged = (Action)Delegate.Combine(LocalizedText.OnLangugageChanged, new Action(OnLangugageChanged));
			OnLangugageChanged();
		}
	}

	private void OnDestroy()
	{
		if (!string.IsNullOrEmpty(LocalizationKey))
		{
			LocalizedText.OnLangugageChanged = (Action)Delegate.Remove(LocalizedText.OnLangugageChanged, new Action(OnLangugageChanged));
		}
	}

	private void OnLangugageChanged()
	{
		m_label.text = LocalizedText.GetText(LocalizationKey);
	}
}
