using System;
using Photon.Pun;
using UnityEngine;

namespace Peak;

[DisallowMultipleComponent]
public class PhotonCleanupHelper : MonoBehaviourPun, IPunInstantiateMagicCallback
{
	private bool wasInstantiated;

	private bool cleanupOccurring;

	private void OnDestroy()
	{
		if (wasInstantiated && !cleanupOccurring)
		{
			GlobalEvents.OnBeforeSceneLoad = (Action<string>)Delegate.Remove(GlobalEvents.OnBeforeSceneLoad, new Action<string>(OnSceneChange));
		}
	}

	public void OnSceneChange(string newSceneName)
	{
		if (!((Object)(object)this == (Object)null))
		{
			cleanupOccurring = true;
			if (wasInstantiated && Object.op_Implicit((Object)(object)((MonoBehaviourPun)this).photonView) && ((MonoBehaviourPun)this).photonView.IsMine)
			{
				PhotonNetwork.Destroy(((MonoBehaviourPun)this).photonView);
			}
		}
	}

	public void OnPhotonInstantiate(PhotonMessageInfo info)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)info.photonView == (Object)(object)((MonoBehaviourPun)this).photonView && GameHandler.IsInGameplayScene)
		{
			wasInstantiated = true;
			GlobalEvents.OnBeforeSceneLoad = (Action<string>)Delegate.Combine(GlobalEvents.OnBeforeSceneLoad, new Action<string>(OnSceneChange));
		}
	}
}
