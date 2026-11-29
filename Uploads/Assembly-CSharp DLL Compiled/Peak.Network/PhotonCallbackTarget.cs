using System;
using Photon.Pun;
using UnityEngine;

namespace Peak.Network;

public abstract class PhotonCallbackTarget : IDisposable
{
	protected PhotonCallbackTarget()
	{
		Application.quitting += Dispose;
		PhotonNetwork.AddCallbackTarget((object)this);
	}

	public virtual void Dispose()
	{
		PhotonNetwork.RemoveCallbackTarget((object)this);
		Application.quitting -= Dispose;
	}
}
