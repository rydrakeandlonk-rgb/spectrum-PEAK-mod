using System;
using System.Collections.Generic;
using System.Linq;
using Photon.Pun;
using UnityEngine;

public class TempleConfig : MonoBehaviourPunCallbacks
{
	private PhotonView view;

	[Range(0f, 1f)]
	public float arrowShooterChance;

	public List<GameObject> columns;

	private List<Vector3> positions = new List<Vector3>();

	public GameObject[] arrowShooters;

	private void Awake()
	{
		view = ((Component)this).GetComponent<PhotonView>();
	}

	private void Start()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < columns.Count; i++)
		{
			positions.Add(columns[i].transform.position);
		}
	}

	public override void OnJoinedRoom()
	{
		((MonoBehaviourPunCallbacks)this).OnJoinedRoom();
		if (view.IsMine)
		{
			view.RPC("CreateTemple_RPC", (RpcTarget)3, new object[1] { (int)DateTime.Now.Ticks });
		}
	}

	[PunRPC]
	public void CreateTemple_RPC(int seed)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		Random.InitState(seed);
		List<GameObject> source = columns;
		source = source.OrderBy((GameObject x) => Random.value).ToList();
		for (int num = 0; num < source.Count; num++)
		{
			source[num].transform.position = positions[num];
			columns[num].transform.localRotation = Quaternion.Euler(new Vector3(0f, 0f, (float)((int)(Random.value * 4f) * 90)));
		}
		for (int num2 = 0; num2 < arrowShooters.Length; num2++)
		{
			if (Random.value < arrowShooterChance)
			{
				arrowShooters[num2].SetActive(true);
			}
			else
			{
				arrowShooters[num2].SetActive(false);
			}
		}
	}

	private void Update()
	{
	}
}
