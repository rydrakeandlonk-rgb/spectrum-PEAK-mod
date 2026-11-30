using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;
using Zorro.Core;

public class PeakSequence : MonoBehaviour
{
	private PhotonView view;

	public GameObject ropeAnchorWithRopePref;

	public Transform ropeSpawnPoint;

	private float waitTime;

	public float timeToWait = 5f;

	public int totalSeconds = 30;

	public int totalWinningSeconds = 5;

	public float lengthOfASecond = 1.5f;

	private bool spawnedRope;

	public RopeAnchorWithRope ropeAnchorInstance;

	public Rope ropeInstance;

	private float timerElapsed;

	private int secondsElapsed;

	private bool endingGame;

	private void Start()
	{
		view = ((Component)this).GetComponent<PhotonView>();
	}

	private void OnDisable()
	{
		if (PhotonNetwork.IsMasterClient)
		{
			if ((Object)(object)ropeAnchorInstance != (Object)null)
			{
				PhotonNetwork.Destroy(((MonoBehaviourPun)ropeAnchorInstance).photonView);
			}
			if ((Object)(object)ropeInstance != (Object)null)
			{
				PhotonNetwork.Destroy(((MonoBehaviourPun)ropeInstance).photonView);
			}
		}
		else
		{
			if ((Object)(object)ropeAnchorInstance != (Object)null)
			{
				((Component)ropeAnchorInstance).gameObject.SetActive(false);
			}
			if ((Object)(object)ropeInstance != (Object)null)
			{
				((Component)ropeInstance).gameObject.SetActive(false);
			}
		}
	}

	private void Update()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (waitTime > timeToWait)
		{
			if (!spawnedRope)
			{
				if (PhotonNetwork.IsMasterClient)
				{
					spawnedRope = true;
					GameObject val = PhotonNetwork.Instantiate(((Object)ropeAnchorWithRopePref).name, ropeSpawnPoint.position, Quaternion.identity, (byte)0, (object[])null);
					ropeAnchorInstance = val.GetComponent<RopeAnchorWithRope>();
					ropeAnchorInstance.ropeSegmentLength = 40f;
					Rope rope = ropeAnchorInstance.SpawnRope();
					view.RPC("SetRopeToClients", (RpcTarget)0, new object[1] { ((Component)rope).GetComponent<PhotonView>() });
				}
			}
			else
			{
				CheckGameComplete();
			}
		}
		if (PhotonNetwork.IsMasterClient && (LoadingScreenHandler.loading || Singleton<MapHandler>.Instance.inNadir))
		{
			view.RPC("RPCUpdateTimer", (RpcTarget)0, new object[2] { -1, true });
		}
		else
		{
			waitTime += Time.deltaTime;
		}
	}

	private void CheckGameComplete()
	{
		if (endingGame || !PhotonNetwork.IsMasterClient)
		{
			return;
		}
		int num = 0;
		List<Character> allPlayerCharacters = PlayerHandler.GetAllPlayerCharacters();
		for (int num2 = allPlayerCharacters.Count - 1; num2 >= 0; num2--)
		{
			if (allPlayerCharacters[num2].data.dead)
			{
				allPlayerCharacters.RemoveAt(num2);
			}
		}
		List<Character> list = new List<Character>();
		foreach (Character item in allPlayerCharacters)
		{
			if (item.data.fullyConscious)
			{
				list.Add(item);
			}
		}
		for (int i = 0; i < allPlayerCharacters.Count; i++)
		{
			if (Character.CheckWinCondition(allPlayerCharacters[i]))
			{
				num++;
			}
		}
		if (num > 0)
		{
			timerElapsed += Time.deltaTime;
			if (LoadingScreenHandler.loading || Singleton<MapHandler>.Instance.inNadir)
			{
				view.RPC("RPCUpdateTimer", (RpcTarget)0, new object[2] { -1, true });
			}
			else if (timerElapsed >= lengthOfASecond)
			{
				if (num >= list.Count && secondsElapsed < totalSeconds - totalWinningSeconds)
				{
					secondsElapsed = totalSeconds - totalWinningSeconds;
				}
				timerElapsed = 0f;
				view.RPC("RPCUpdateTimer", (RpcTarget)0, new object[2] { secondsElapsed, false });
				secondsElapsed++;
				if (secondsElapsed > totalSeconds)
				{
					endingGame = true;
					Character.localCharacter.EndGame();
				}
			}
		}
		else
		{
			secondsElapsed = 0;
			timerElapsed = 0f;
			view.RPC("RPCUpdateTimer", (RpcTarget)0, new object[2] { -1, false });
		}
	}

	[PunRPC]
	public void SetRopeToClients(PhotonView v)
	{
		ropeInstance = ((Component)v).GetComponent<Rope>();
	}

	[PunRPC]
	private void RPCUpdateTimer(int seconds, bool disableMe)
	{
		if (seconds == -1)
		{
			GUIManager.instance.endgame.Disable();
		}
		else
		{
			GUIManager.instance.endgame.UpdateCounter(totalSeconds - seconds);
		}
		if (disableMe)
		{
			((Component)this).gameObject.SetActive(false);
		}
	}
}
