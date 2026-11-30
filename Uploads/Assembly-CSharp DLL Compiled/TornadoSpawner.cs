using Photon.Pun;
using UnityEngine;

public class TornadoSpawner : MonoBehaviour
{
	public float minSpawnTimeFirst = 30f;

	public float maxSpawnTimeFirst = 300f;

	public float minSpawnTime = 30f;

	public float maxSpawnTime = 300f;

	private float untilNext;

	private bool firstTime = true;

	private PhotonView view;

	private void Start()
	{
		untilNext = Random.Range(minSpawnTimeFirst, maxSpawnTimeFirst);
		view = ((Component)this).GetComponent<PhotonView>();
		if (RunSettings.GetValue(RunSettings.SETTINGTYPE.Hazard_Tornado) == 0)
		{
			((Behaviour)this).enabled = false;
		}
	}

	private void Update()
	{
		if (PhotonNetwork.IsMasterClient)
		{
			untilNext -= Time.deltaTime;
			if (untilNext <= 0f)
			{
				SpawnTornado();
				untilNext = Random.Range(minSpawnTime, maxSpawnTime);
			}
		}
	}

	private void SpawnTornado()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		PhotonNetwork.Instantiate("Tornado", GetSpawnPos(), Quaternion.identity, (byte)0, (object[])null).GetComponent<PhotonView>().RPC("RPCA_InitTornado", (RpcTarget)0, new object[1] { view.ViewID });
	}

	private Vector3 GetSpawnPos()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Transform val = ((Component)this).transform.Find("TornadoPoints");
		return val.GetChild(Random.Range(0, val.childCount)).position;
	}
}
