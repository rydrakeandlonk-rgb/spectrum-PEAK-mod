using System.Collections;
using Photon.Pun;
using UnityEngine;

public class RunStarter : MonoBehaviour
{
	private IEnumerator Start()
	{
		while (!PhotonNetwork.InRoom || !Object.op_Implicit((Object)(object)Character.localCharacter) || LoadingScreenHandler.loading)
		{
			yield return null;
		}
		StartRun();
	}

	private void StartRun()
	{
		RunManager.Instance.StartRun();
	}
}
