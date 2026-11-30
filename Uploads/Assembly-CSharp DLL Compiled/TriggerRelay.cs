using Photon.Pun;
using UnityEngine;

public class TriggerRelay : MonoBehaviour
{
	internal PhotonView view;

	private void Awake()
	{
		view = ((Component)this).GetComponent<PhotonView>();
	}

	[PunRPC]
	public void RPCA_Trigger(int childID)
	{
		Transform child = ((Component)this).transform.GetChild(childID);
		TriggerEvent triggerEvent = default;
		if (Object.op_Implicit((Object)(object)child) && ((Component)child).TryGetComponent<TriggerEvent>(ref triggerEvent))
		{
			triggerEvent.Trigger();
		}
	}

	[PunRPC]
	public void RPCA_TriggerWithTarget(int childID, int targetID)
	{
		((Component)((Component)this).transform.GetChild(childID)).GetComponent<SlipperyJellyfish>().Trigger(targetID);
	}
}
