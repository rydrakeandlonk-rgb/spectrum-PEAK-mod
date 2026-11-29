using System.Collections;
using TMPro;
using UnityEngine;

public class BadgeManager : MonoBehaviour
{
	private BadgeUI _selectedBadge;

	public GameObject badgePopup;

	public Animator badgePopupAnim;

	public TextMeshProUGUI badgePopupName;

	public TextMeshProUGUI badgePopupDescription;

	public BadgeData[] badgeData;

	private BadgeUI[] badges;

	public bool initBadgesOnEnable;

	private Coroutine m_initRoutine;

	public BadgeUI selectedBadge
	{
		get
		{
			return _selectedBadge;
		}
		set
		{
			_selectedBadge = value;
			if ((Object)(object)_selectedBadge != (Object)null && (Object)(object)_selectedBadge.data != (Object)null)
			{
				if (_selectedBadge.data.IsLocked && !_selectedBadge.onEndScreen)
				{
					((TMP_Text)badgePopupName).text = "???";
					if (_selectedBadge.data.secret)
					{
						((TMP_Text)badgePopupDescription).text = "???";
					}
					else
					{
						((TMP_Text)badgePopupDescription).text = LocalizedText.GetText(LocalizedText.GetDescriptionIndex(_selectedBadge.data.displayName));
					}
				}
				else
				{
					((TMP_Text)badgePopupName).text = LocalizedText.GetText(LocalizedText.GetNameIndex(_selectedBadge.data.displayName));
					((TMP_Text)badgePopupDescription).text = LocalizedText.GetText(LocalizedText.GetDescriptionIndex(_selectedBadge.data.displayName));
				}
			}
			else
			{
				((TMP_Text)badgePopupName).text = "???";
				((TMP_Text)badgePopupDescription).text = LocalizedText.GetText("BADGELOCKED");
			}
			badgePopupAnim.Play("Popup", 0, 0f);
		}
	}

	public void InheritData(BadgeManager other)
	{
		badgeData = new BadgeData[other.badgeData.Length];
		other.badgeData.CopyTo(badgeData, 0);
	}

	private void OnEnable()
	{
		selectedBadge = null;
		if (initBadgesOnEnable && m_initRoutine == null)
		{
			m_initRoutine = ((MonoBehaviour)this).StartCoroutine(InitBadges());
		}
	}

	public BadgeData GetBadgeData(ACHIEVEMENTTYPE achievementType)
	{
		BadgeData[] array = this.badgeData;
		foreach (BadgeData badgeData in array)
		{
			if (!((Object)(object)badgeData == (Object)null) && badgeData.linkedAchievement == achievementType)
			{
				return badgeData;
			}
		}
		return null;
	}

	private IEnumerator InitBadges()
	{
		badges = ((Component)this).GetComponentsInChildren<BadgeUI>();
		while (!AchievementManager.GotStats)
		{
			yield return null;
		}
		for (int i = 0; i < badges.Length; i++)
		{
			if (i < badgeData.Length)
			{
				badges[i].Init(badgeData[i]);
			}
			else
			{
				badges[i].Init(null);
			}
		}
		m_initRoutine = null;
	}

	private void Update()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		badgePopup.SetActive((Object)(object)selectedBadge != (Object)null);
		if (Object.op_Implicit((Object)(object)selectedBadge))
		{
			badgePopup.transform.position = ((Component)selectedBadge).transform.position;
		}
	}

	public void AddAllToCSV()
	{
		for (int i = 0; i < badgeData.Length; i++)
		{
			badgeData[i].AddToCSV();
		}
	}
}
