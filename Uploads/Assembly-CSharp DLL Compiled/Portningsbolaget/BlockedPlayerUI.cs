using System;
using Portningsbolaget.Platforms;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Portningsbolaget;

public class BlockedPlayerUI : MonoBehaviour
{
	public TMP_Text m_NicknameText;

	public Button m_unblockButton;

	private BlocklistTable m_table;

	private BlockedPlayer m_player;

	public Button Button => m_unblockButton;

	public BlockedPlayer Player => m_player;

	public void Initialise(BlocklistTable table, BlockedPlayer player)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected Obj, but got Unknown
		m_table = table;
		m_player = player;
		((Object)((Component)this).gameObject).name = m_player.Nickname;
		if (player.OnPlatform)
		{
			m_NicknameText.text = m_player.Nickname;
		}
		else
		{
			PlatformManager.Platform.FilterProfanity(m_player.Nickname, (Action<string>)((string result) =>
			{
				m_NicknameText.text = result;
			}));
		}
		if (player.OnPlatform)
		{
			((Component)m_unblockButton).gameObject.SetActive(false);
		}
		else
		{
			((UnityEvent)m_unblockButton.onClick).AddListener((UnityAction)OnUnblockButton);
		}
	}

	public void Connect(Button previous)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)previous == (Object)null))
		{
			Navigation navigation = ((Selectable)m_unblockButton).navigation;
			navigation.selectOnUp = (Selectable)(object)previous;
			((Selectable)m_unblockButton).navigation = navigation;
			navigation = ((Selectable)previous).navigation;
			navigation.selectOnDown = (Selectable)(object)m_unblockButton;
			((Selectable)previous).navigation = navigation;
		}
	}

	public void Select()
	{
		Button unblockButton = m_unblockButton;
		if (unblockButton != null)
		{
			((Selectable)unblockButton).Select();
		}
	}

	public void SelectNeighbour()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Navigation navigation = ((Selectable)m_unblockButton).navigation;
		if ((Object)(object)navigation.selectOnUp != (Object)null)
		{
			navigation.selectOnUp.Select();
			return;
		}
		if ((Object)(object)navigation.selectOnDown != (Object)null)
		{
			navigation.selectOnDown.Select();
			return;
		}
		Button unblockButton = m_unblockButton;
		if (unblockButton != null)
		{
			((Selectable)unblockButton).Select();
		}
	}

	private void OnUnblockButton()
	{
		m_table.UnblockPlayer(this);
	}
}
