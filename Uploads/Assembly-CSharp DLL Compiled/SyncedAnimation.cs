using Photon.Pun;
using UnityEngine;

public class SyncedAnimation : MonoBehaviour
{
	private PhotonView view;

	private Animator anim;

	private float syncCounter;

	private void Start()
	{
		view = ((Component)this).GetComponent<PhotonView>();
		anim = ((Component)this).GetComponent<Animator>();
	}

	private void Update()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (PhotonNetwork.IsMasterClient)
		{
			syncCounter += Time.deltaTime;
			if (syncCounter > 5f)
			{
				PhotonView val = view;
				object[] array = new object[1];
				AnimatorStateInfo currentAnimatorStateInfo = anim.GetCurrentAnimatorStateInfo(0);
				array[0] = currentAnimatorStateInfo.normalizedTime % 1f;
				val.RPC("RPCA_SyncAnim", (RpcTarget)0, array);
				syncCounter = 0f;
			}
		}
	}

	[PunRPC]
	public void RPCA_SyncAnim(float syncTime)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)anim))
		{
			Animator val = anim;
			AnimatorStateInfo currentAnimatorStateInfo = anim.GetCurrentAnimatorStateInfo(0);
			val.Play(currentAnimatorStateInfo.shortNameHash, 0, syncTime);
		}
	}
}
