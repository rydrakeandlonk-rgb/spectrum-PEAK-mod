using System.Collections;
using Photon.Pun;
using UnityEngine;

namespace Peak;

public class LoadRunSettingsOnStart : MonoBehaviour
{
	private IEnumerator Start()
	{
		while (!PhotonNetwork.InRoom || !Object.op_Implicit((Object)(object)Character.localCharacter))
		{
			yield return null;
		}
		RunSettings.LoadFromDisk();
	}
}
