using System;
using Photon.Pun;
using UnityEngine;

public class Action_PlayItemAnimation : ItemAction
{
	public Animator anim;

	public string animationName;

	public bool useRPC;

	public bool useBool;

	private bool _toggle;

	public override void RunAction()
	{
		if (useRPC)
		{
			((MonoBehaviourPun)item).photonView.RPC("PlayAnimationRPC", (RpcTarget)0, Array.Empty<object>());
		}
		else
		{
			PlayAnimation();
		}
	}

	[PunRPC]
	public void PlayAnimationRPC()
	{
		PlayAnimation();
	}

	private void PlayAnimation()
	{
		if (useBool)
		{
			_toggle = !_toggle;
			anim.SetBool(animationName, _toggle);
		}
		else
		{
			anim.Play(animationName, 0, 0f);
		}
	}
}
