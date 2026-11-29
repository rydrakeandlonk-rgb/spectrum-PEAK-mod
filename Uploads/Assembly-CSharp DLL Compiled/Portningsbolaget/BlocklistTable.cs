using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using Portningsbolaget.Platforms;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Portningsbolaget;

public class BlocklistTable : MonoBehaviour
{
	private struct BlockListUpdateData
	{
		public Action<List<BlockedPlayer>> Callback;

		public List<BlockedPlayer> Value;
	}

	private static BlocklistTable s_instance;

	public BlocklistPopup m_popup;

	public BlockedPlayerUI m_prefab;

	public RectTransform m_content;

	public RectTransform m_savedGroup;

	public RectTransform m_platformGroup;

	public TMP_Text m_savedEmptyText;

	public TMP_Text m_platformEmptyText;

	private bool m_saveReady;

	private bool m_platformReady;

	private bool m_initialized;

	private bool m_initializing;

	private bool m_saving;

	private bool m_updatingList;

	private bool m_wantToUpdate;

	private MonoBehaviour m_routineRunner;

	private List<BlockedPlayerUI> m_savedHandlers = new List<BlockedPlayerUI>();

	private List<BlockedPlayerUI> m_platformHandlers = new List<BlockedPlayerUI>();

	private List<BlockedPlayer> m_previousPlayers;

	private const string FILENAME = "Blocklist";

	private const int SAVE_SLOT = 0;

	private object m_blockListUpdateLock = new object();

	private Queue<BlockListUpdateData> m_blockListUpdateQueue = new Queue<BlockListUpdateData>();

	public static BlocklistTable Instance => s_instance;

	public bool Initialised => m_initialized;

	public bool HasBlockedPlayers
	{
		get
		{
			List<BlockedPlayerUI> savedHandlers = m_savedHandlers;
			if (savedHandlers == null || savedHandlers.Count <= 0)
			{
				List<BlockedPlayerUI> platformHandlers = m_platformHandlers;
				if (platformHandlers == null)
				{
					return false;
				}
				return platformHandlers.Count > 0;
			}
			return true;
		}
	}

	public event Action<BlockedPlayer> OnBlocked;

	public event Action<BlockedPlayer> OnUnblocked;

	public void Initialise()
	{
		if (m_initialized || m_initializing || m_updatingList)
		{
			return;
		}
		Debug.Log((object)"Initialising Blocklist");
		m_initializing = true;
		m_routineRunner = (MonoBehaviour)(object)Object.FindFirstObjectByType<EmptyBehaviour>();
		if ((Object)(object)m_routineRunner == (Object)null)
		{
			Debug.LogError((object)"Missing Coroutine Runner");
			m_initializing = false;
			return;
		}
		UpdateBlocklistEvents(subscribe: true);
		PlatformManager.Platform.RequestSaveExists("Blocklist", (Action<FileResult>)((FileResult result) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Invalid comparison between Unknown and I4
			if ((int)result == 2)
			{
				Debug.Log((object)"Found No Blocklist...");
				SaveBlocklist();
			}
			Refresh();
		}));
	}

	private void UpdateBlocklistEvents(bool subscribe)
	{
	}

	public void Refresh()
	{
		Debug.Log((object)"Refreshing Blocklist...");
		if (m_updatingList)
		{
			m_wantToUpdate = true;
			Debug.Log((object)"[BlocklistTable] Already Updating Blocklist, rembering request and returning when no longer busy!");
			return;
		}
		if ((Object)(object)m_savedGroup != (Object)null)
		{
			for (int num = ((Transform)m_savedGroup).childCount - 1; num >= 0; num--)
			{
				Object.Destroy((Object)(object)((Component)((Transform)m_savedGroup).GetChild(num)).gameObject);
			}
		}
		if ((Object)(object)m_platformGroup != (Object)null)
		{
			for (int num2 = ((Transform)m_platformGroup).childCount - 1; num2 >= 0; num2--)
			{
				Object.Destroy((Object)(object)((Component)((Transform)m_platformGroup).GetChild(num2)).gameObject);
			}
		}
		m_savedHandlers.Clear();
		m_platformHandlers.Clear();
		UpdateListAsync(InstantiateList);
	}

	private void InstantiateList(List<BlockedPlayer> players)
	{
		Debug.Log((object)"Updating Blocklist");
		foreach (BlockedPlayer player in players)
		{
			Instantiate(player);
			if (!m_initialized)
			{
				OnBlocked?.Invoke(player);
			}
		}
		if (m_previousPlayers != null)
		{
			foreach (BlockedPlayer previousPlayer in m_previousPlayers)
			{
				bool flag = false;
				foreach (BlockedPlayer player2 in players)
				{
					if (previousPlayer.AccountHash == player2.AccountHash)
					{
						flag = true;
						break;
					}
				}
				if (!flag && !m_initialized)
				{
					OnUnblocked?.Invoke(previousPlayer);
				}
			}
		}
		m_previousPlayers = players;
		UpdateInfoText();
		RebuildLayout();
		m_initialized = true;
		m_initializing = false;
		m_updatingList = false;
	}

	private async Task UpdateListAsync(Action<List<BlockedPlayer>> callback)
	{
		m_updatingList = true;
		m_saveReady = false;
		m_platformReady = false;
		m_initialized = false;
		List<BlockedPlayer> players = new List<BlockedPlayer>();
		while (m_saving)
		{
			await Task.Delay(100);
		}
		FetchSavedPlayers(players);
		while (!m_saveReady)
		{
			await Task.Delay(100);
		}
		FetchPlatformPlayers(players);
		while (!m_platformReady)
		{
			await Task.Delay(100);
		}
		lock (m_blockListUpdateLock)
		{
			m_blockListUpdateQueue.Enqueue(new BlockListUpdateData
			{
				Callback = callback,
				Value = players
			});
		}
	}

	private IEnumerator UpdateList()
	{
		m_updatingList = true;
		m_saveReady = false;
		m_platformReady = false;
		m_initialized = false;
		List<BlockedPlayer> players = new List<BlockedPlayer>();
		yield return (object)new WaitWhile((Func<bool>)(() => m_saving));
		FetchSavedPlayers(players);
		yield return (object)new WaitUntil((Func<bool>)(() => m_saveReady));
		FetchPlatformPlayers(players);
		yield return (object)new WaitUntil((Func<bool>)(() => m_platformReady));
		Debug.Log((object)"Updating Blocklist");
		foreach (BlockedPlayer item in players)
		{
			Instantiate(item);
			if (!m_initialized)
			{
				OnBlocked?.Invoke(item);
			}
		}
		if (m_previousPlayers != null)
		{
			foreach (BlockedPlayer previousPlayer in m_previousPlayers)
			{
				bool flag = false;
				foreach (BlockedPlayer item2 in players)
				{
					if (previousPlayer.AccountHash == item2.AccountHash)
					{
						flag = true;
						break;
					}
				}
				if (!flag && !m_initialized)
				{
					OnUnblocked?.Invoke(previousPlayer);
				}
			}
		}
		m_previousPlayers = players;
		UpdateInfoText();
		RebuildLayout();
		m_initialized = true;
		m_initializing = false;
		m_updatingList = false;
	}

	private void FetchSavedPlayers(List<BlockedPlayer> players)
	{
		Debug.Log((object)"Loading Saved Blocklist...");
		PlatformManager.Platform.RequestLoadAsync("Blocklist", (Action<FileResult, byte[]>)((FileResult result, byte[] data) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			if ((int)result != 0)
			{
				m_saveReady = true;
			}
			else
			{
				StringReader stringReader = new StringReader(Encoding.ASCII.GetString(data));
				while (stringReader.Peek() != -1)
				{
					string text = stringReader.ReadLine();
					if (!string.IsNullOrEmpty(text))
					{
						BlockedPlayer item = default;
						if (!item.Deserialize(text))
						{
							Debug.LogError((object)$"Failed to deserialize BlockedPlayer: {data}");
						}
						else
						{
							Debug.Log((object)("Adding Blocked Player: " + item.ToString()));
							players.Add(item);
						}
					}
				}
				m_saveReady = true;
			}
		}));
	}

	private void FetchPlatformPlayers(List<BlockedPlayer> players)
	{
		Debug.Log((object)"Loading Platform Blocklist...");
	}

	private BlockedPlayer GetPlayer(string nickname, int accountHash, bool onPlatform)
	{
		return new BlockedPlayer
		{
			Nickname = nickname,
			AccountHash = accountHash,
			OnPlatform = onPlatform
		};
	}

	private void Instantiate(BlockedPlayer player)
	{
		RectTransform val = (player.OnPlatform ? m_platformGroup : m_savedGroup);
		BlockedPlayerUI blockedPlayerUI = Object.Instantiate<BlockedPlayerUI>(m_prefab, (Transform)(object)val);
		if (!player.OnPlatform)
		{
			if (m_savedHandlers.Count > 0)
			{
				List<BlockedPlayerUI> savedHandlers = m_savedHandlers;
				blockedPlayerUI.Connect(savedHandlers[savedHandlers.Count - 1].Button);
			}
			else
			{
				blockedPlayerUI.Connect(m_popup.m_closeButton);
			}
			m_savedHandlers.Add(blockedPlayerUI);
		}
		else
		{
			m_platformHandlers.Add(blockedPlayerUI);
		}
		blockedPlayerUI.Initialise(this, player);
	}

	public static int GetAccountHash(string accountId)
	{
		if (string.IsNullOrEmpty(accountId))
		{
			Debug.LogError((object)"Invalid Account Id");
			return 0;
		}
		return accountId.GetHashCode();
	}

	public bool Contains(PhotonView playerView)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		Player controller = playerView.Controller;
		Hashtable customProperties = controller.CustomProperties;
		int accountHash = GetAccountHash((string)customProperties[(object)"UserID"]);
		bool onPlatform = (string)customProperties[(object)"PlatformFamily"] == ((object)PlatformUtility.CurrentPlatform/*cast due to constrained. prefix*/).ToString();
		return Contains(controller.NickName, accountHash, onPlatform);
	}

	public bool Contains(BlockedPlayer player)
	{
		return Contains(player.Nickname, player.AccountHash, player.OnPlatform);
	}

	public bool Contains(string nickname, int accountHash, bool onPlatform)
	{
		if (!m_initialized && !m_updatingList)
		{
			Debug.LogWarning((object)"Blocklist is not Initialized");
			Initialise();
			return false;
		}
		if (string.IsNullOrEmpty(nickname) || accountHash == 0)
		{
			Debug.LogError((object)$"Invalid Player Info: Nickname {nickname} Account {accountHash}");
			return false;
		}
		return (onPlatform ? m_platformHandlers : m_savedHandlers).Exists((BlockedPlayerUI p) => p.Player.Has(nickname, accountHash, onPlatform));
	}

	public void BlockPlayer(string nickname, int accountHash, bool onPlatform)
	{
		if (string.IsNullOrEmpty(nickname) || accountHash == 0)
		{
			Debug.LogError((object)$"Failed Blocking Player: Nickname {nickname} Account {accountHash}");
			return;
		}
		Debug.Log((object)$"Blocking Player: Nickname {nickname} Account {accountHash}");
		BlockedPlayer player = GetPlayer(nickname, accountHash, onPlatform);
		Instantiate(player);
		UpdateInfoText();
		RebuildLayout();
		if (!onPlatform)
		{
			SaveBlocklist();
		}
		OnBlocked?.Invoke(player);
	}

	public void UnblockPlayer(string nickname, int accountHash, bool onPlatform)
	{
		if (string.IsNullOrEmpty(nickname) || accountHash == 0)
		{
			Debug.LogError((object)$"Failed Unblocking Player: Nickname {nickname} Account {accountHash}");
			return;
		}
		BlockedPlayerUI blockedPlayer = (onPlatform ? m_platformHandlers : m_savedHandlers).Find((BlockedPlayerUI h) => h.Player.Has(nickname, accountHash, onPlatform));
		UnblockPlayer(blockedPlayer);
	}

	public void UnblockPlayer(BlockedPlayerUI blockedPlayer)
	{
		if ((Object)(object)blockedPlayer == (Object)null)
		{
			Debug.LogError((object)"Failed Unblocking Player");
			return;
		}
		BlockedPlayer player = blockedPlayer.Player;
		List<BlockedPlayerUI> list = (player.OnPlatform ? m_platformHandlers : m_savedHandlers);
		int num = list.IndexOf(blockedPlayer);
		if (num < 0)
		{
			Debug.LogError((object)$"Failed Unblocking Player: Nickname {player.Nickname} Account {player.AccountHash}");
			return;
		}
		Debug.Log((object)$"Unblocking Player: Nickname {player.Nickname} Account {player.AccountHash}");
		BlockedPlayerUI blockedPlayerUI = ((num > 0) ? list[num - 1] : null);
		BlockedPlayerUI blockedPlayerUI2 = ((num < list.Count - 1) ? list[num + 1] : null);
		if ((Object)(object)blockedPlayerUI2 != (Object)null && !blockedPlayerUI2.Player.OnPlatform)
		{
			if ((Object)(object)blockedPlayerUI != (Object)null)
			{
				blockedPlayerUI2.Connect(blockedPlayerUI.Button);
			}
			else
			{
				blockedPlayerUI2.Connect(m_popup.m_closeButton);
			}
		}
		blockedPlayer.SelectNeighbour();
		list.RemoveAt(num);
		Object.Destroy((Object)(object)((Component)blockedPlayer).gameObject);
		UpdateInfoText();
		RebuildLayout();
		if (!player.OnPlatform)
		{
			SaveBlocklist();
		}
		OnUnblocked?.Invoke(player);
	}

	private void SaveBlocklist()
	{
		Debug.Log((object)"Saving Blocklist...");
		StringBuilder stringBuilder = new StringBuilder();
		m_saving = true;
		foreach (BlockedPlayerUI savedHandler in m_savedHandlers)
		{
			stringBuilder.AppendLine(savedHandler.Player.Serialize());
		}
		byte[] bytes = Encoding.ASCII.GetBytes(stringBuilder.ToString());
		PlatformManager.Platform.RequestSave("Blocklist", bytes, (Action<FileResult>)((FileResult result) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			if ((int)result == 0)
			{
				Debug.Log((object)"Successfully Saved Blocklist");
			}
			else
			{
				Debug.Log((object)"Failed Saving Blocklist");
			}
			m_saving = false;
		}));
	}

	public void SelectFirst()
	{
		if (m_savedHandlers.Count > 0)
		{
			m_savedHandlers[0].Select();
		}
		else
		{
			((Selectable)m_popup.m_closeButton).Select();
		}
	}

	private void UpdateInfoText()
	{
		((Component)m_savedEmptyText).gameObject.SetActive(m_savedHandlers.Count == 0);
		((Component)m_platformEmptyText).gameObject.SetActive(m_platformHandlers.Count == 0);
	}

	private void RebuildLayout()
	{
		if (m_popup.IsVisible)
		{
			m_routineRunner.StartCoroutine(RebuildLayoutRoutine());
		}
	}

	private IEnumerator RebuildLayoutRoutine()
	{
		yield return null;
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_content);
	}
}
