using Photon.Pun;
using UnityEngine;

public class Action_BookOfBonesAnim : MonoBehaviour
{
	public Animator anim;

	public Item item;

	private bool usingLocal;

	private bool usingOnSkeleton;

	private void Update()
	{
		if ((!Object.op_Implicit((Object)(object)item.holderCharacter) || item.holderCharacter.IsLocal) && !usingOnSkeleton)
		{
			if ((item.isUsingPrimary || item.isUsingSecondary) && !usingLocal)
			{
				Open(usingOnSkeleton: false);
			}
			else if (!item.isUsingPrimary && !item.isUsingSecondary && usingLocal)
			{
				Close();
			}
		}
	}

	public void Open(bool usingOnSkeleton)
	{
		this.usingOnSkeleton = usingOnSkeleton;
		((MonoBehaviourPun)item).photonView.RPC("BookOfBonesAnimRPC", (RpcTarget)0, new object[1] { true });
	}

	public void Close()
	{
		usingOnSkeleton = false;
		((MonoBehaviourPun)item).photonView.RPC("BookOfBonesAnimRPC", (RpcTarget)0, new object[1] { false });
	}

	[PunRPC]
	private void BookOfBonesAnimRPC(bool isUsing)
	{
		anim.SetBool("Using", isUsing);
		usingLocal = isUsing;
	}
}
