using Photon.Pun;
using UnityEngine;

public class EruptionSpawner : MonoBehaviour
{
	private float counter = 10f;

	public GameObject eruption;

	private PhotonView photonView;

	private Transform min;

	private Transform max;

	private void Start()
	{
		min = ((Component)this).transform.GetChild(0);
		max = ((Component)this).transform.GetChild(1);
		photonView = ((Component)this).GetComponent<PhotonView>();
	}

	private void Update()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		if (PhotonNetwork.IsMasterClient && HelperFunctions.AnyPlayerInZRange(min.position.z, max.position.z))
		{
			counter -= Time.deltaTime;
			if (counter < 0f)
			{
				counter = Random.Range(-5f, 15f);
				Vector3 position = ((Component)this).transform.position;
				position.x += Random.Range(-155f, 155f);
				position.z += Random.Range(-140f, 140f);
				photonView.RPC("RPCA_SpawnEruption", (RpcTarget)0, new object[1] { position });
			}
		}
	}

	[PunRPC]
	public void RPCA_SpawnEruption(Vector3 position)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Object.Instantiate<GameObject>(eruption, position, Quaternion.LookRotation(Vector3.up));
	}
}
