using System.Collections;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using pworld.Scripts.Extensions;

public class RopeAnchorProjectile : MonoBehaviourPunCallbacks
{
	public PhotonView photonView;

	public bool shot;

	private Vector3 startPosition;

	private Quaternion startRotation;

	private Vector3 lastShotTo;

	private float lastShotTravelTime;

	private float lastShotRopeLength;

	private Vector3 lastShotFlyingRotation;

	public override void OnPlayerEnteredRoom(Player newPlayer)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		((MonoBehaviourPunCallbacks)this).OnPlayerEnteredRoom(newPlayer);
		if (PhotonNetwork.IsMasterClient && shot)
		{
			photonView.RPC("GetShot", newPlayer, new object[4] { lastShotTo, lastShotTravelTime, lastShotRopeLength, lastShotFlyingRotation });
		}
	}

	private void Awake()
	{
		photonView = ((Component)this).GetComponent<PhotonView>();
	}

	[PunRPC]
	public void GetShot(Vector3 to, float travelTime, float ropeLength, Vector3 flyingRotation)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		lastShotTo = to;
		lastShotTravelTime = travelTime;
		lastShotRopeLength = ropeLength;
		lastShotFlyingRotation = flyingRotation;
		shot = true;
		startRotation = ((Component)this).transform.rotation;
		startPosition = ((Component)this).transform.position;
		((MonoBehaviour)this).StartCoroutine(SpawnRopeRoutine());
		IEnumerator SpawnRopeRoutine()
		{
			float travelledTime = 0f;
			((Component)this).transform.rotation = ExtQuaternion.FromUpAndRightPrioUp(Vector3.down, flyingRotation);
			while (travelledTime < travelTime)
			{
				travelledTime += Time.deltaTime;
				((Component)this).transform.position = Vector3.Lerp(startPosition, to, ExtDataTypes.Clamp01(travelledTime / travelTime));
				yield return null;
			}
			((Component)this).transform.position = to;
			((Component)this).transform.rotation = startRotation;
			AnimationJuice component = ((Component)this).GetComponent<AnimationJuice>();
			component.PlayParticle(0);
			component.Screenshake(15f);
			RopeAnchorWithRope component2 = ((Component)this).GetComponent<RopeAnchorWithRope>();
			component2.ropeSegmentLength = ropeLength;
			component2.SpawnRope();
		}
	}
}
