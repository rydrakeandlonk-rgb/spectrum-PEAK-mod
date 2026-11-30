using System.Collections;
using Photon.Pun;
using UnityEngine;
using pworld.Scripts.Extensions;

public class RopeAnchorWithRope : MonoBehaviourPunCallbacks
{
	public float ropeSegmentLength = 20f;

	public float spoolOutTime = 5f;

	public GameObject ropePrefab;

	public GameObject ropeInstance;

	public RopeAnchor anchor;

	public Rope rope;

	public override void OnJoinedRoom()
	{
		((MonoBehaviourPunCallbacks)this).OnJoinedRoom();
		SpawnRope();
	}

	public Rope SpawnRope()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (!((MonoBehaviourPun)this).photonView.IsMine)
		{
			return null;
		}
		ropeInstance = PhotonNetwork.Instantiate(((Object)ropePrefab).name, anchor.anchorPoint.position, anchor.anchorPoint.rotation, (byte)0, (object[])null);
		rope = ropeInstance.GetComponent<Rope>();
		rope.Segments = ropeSegmentLength;
		((MonoBehaviourPun)rope).photonView.RPC("AttachToAnchor_Rpc", (RpcTarget)3, new object[2] { anchor.photonView, ropeSegmentLength });
		((MonoBehaviour)this).StartCoroutine(SpoolOut());
		return rope;
		IEnumerator SpoolOut()
		{
			float elapsed = 0f;
			while (elapsed < spoolOutTime)
			{
				elapsed += Time.deltaTime;
				rope.Segments = Mathf.Lerp(0f, ropeSegmentLength, ExtDataTypes.Clamp01(elapsed / spoolOutTime));
				yield return null;
			}
		}
	}

	public virtual void Awake()
	{
		anchor = ((Component)this).GetComponent<RopeAnchor>();
	}
}
