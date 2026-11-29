using Photon.Pun;
using UnityEngine;

public class Action_Spawn : ItemAction
{
	public GameObject objectToSpawn;

	public Transform spawnPoint;

	public override void RunAction()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)spawnPoint == (Object)null)
		{
			spawnPoint = ((Component)this).transform;
		}
		((MonoBehaviourPun)item).photonView.RPC("RPCSpawn", (RpcTarget)0, new object[2]
		{
			((Component)spawnPoint).transform.position,
			((Component)spawnPoint).transform.rotation
		});
	}

	[PunRPC]
	public void RPCSpawn(Vector3 position, Quaternion rotation)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Object.Instantiate<GameObject>(objectToSpawn, position, rotation);
	}
}
