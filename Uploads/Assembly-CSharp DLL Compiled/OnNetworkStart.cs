using Photon.Pun;

public abstract class OnNetworkStart : MonoBehaviourPunCallbacks
{
	private bool hasRunNetworkStart;

	private void Start()
	{
		TryRunningNetworkStart();
	}

	public override void OnJoinedRoom()
	{
		((MonoBehaviourPunCallbacks)this).OnJoinedRoom();
		TryRunningNetworkStart();
	}

	private void TryRunningNetworkStart()
	{
		if (!hasRunNetworkStart && PhotonNetwork.InRoom)
		{
			NetworkStart();
			hasRunNetworkStart = true;
		}
	}

	public abstract void NetworkStart();
}
