using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Portningsbolaget;

public class PlayerUIHandler : MonoBehaviour
{
	public Transform InstantiationTransform;

	public GameObject cellPrefab;

	private Dictionary<int, PlayerUI> m_PlayerCells = new Dictionary<int, PlayerUI>();

	private List<int> m_cellsToRemove = new List<int>(4);

	private static List<PlayerUI> m_PlayerUIs = new List<PlayerUI>();

	private static MonoBehaviour m_coroutineRunner = null;

	private Coroutine m_assignCoroutine;

	private Coroutine m_updateCoroutine;

	public static MonoBehaviour CoroutineRunner => m_coroutineRunner;

	public void Start()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		GameObject val = new GameObject("[PlayerUI Runner]");
		m_coroutineRunner = (MonoBehaviour)(object)val.AddComponent<EmptyBehaviour>();
		Object.DontDestroyOnLoad((Object)val);
	}

	private IEnumerator OnAssignPlayer()
	{
		yield return null;
	}

	private IEnumerator OnUpdate()
	{
		while (true)
		{
			foreach (PlayerUI playerUI in m_PlayerUIs)
			{
				playerUI.UpdateCell();
			}
			yield return null;
		}
	}

	private void OnDestroy()
	{
		if (m_assignCoroutine != null)
		{
			MonoBehaviour coroutineRunner = m_coroutineRunner;
			if (coroutineRunner != null)
			{
				coroutineRunner.StopCoroutine(m_assignCoroutine);
			}
		}
		if (m_updateCoroutine != null)
		{
			MonoBehaviour coroutineRunner2 = m_coroutineRunner;
			if (coroutineRunner2 != null)
			{
				coroutineRunner2.StopCoroutine(m_updateCoroutine);
			}
		}
		if ((Object)(object)m_coroutineRunner != (Object)null)
		{
			Object.Destroy((Object)(object)((Component)m_coroutineRunner).gameObject);
		}
	}

	public static void TryAddPlayerUI(PlayerUI player)
	{
		if (!m_PlayerUIs.Contains(player))
		{
			m_PlayerUIs.Add(player);
		}
	}

	public static void TryRemovePlayerUI(PlayerUI player)
	{
		if (m_PlayerUIs.Contains(player))
		{
			m_PlayerUIs.Remove(player);
		}
	}

	public static PlayerUI GetSelected()
	{
		for (int i = 0; i < m_PlayerUIs.Count; i++)
		{
			PlayerUI playerUI = m_PlayerUIs[i];
			if (playerUI.Selected)
			{
				return playerUI;
			}
		}
		return null;
	}
}
