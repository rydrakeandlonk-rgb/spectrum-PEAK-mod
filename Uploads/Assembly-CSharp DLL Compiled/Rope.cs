using System;
using System.Collections.Generic;
using System.Linq;
using Peak.Network;
using Photon.Pun;
using Photon.Realtime;
using Unity.Mathematics;
using UnityEngine;
using Zorro.Core;
using pworld.Scripts.Extensions;

[DefaultExecutionOrder(100000)]
public class Rope : MonoBehaviourPunCallbacks, IPunOwnershipCallbacks
{
	public enum ATTACHMENT
	{
		unattached,
		inSpool,
		anchored
	}

	public float spacing = 0.75f;

	public float climberGravity = 1f;

	public float slurpTime = 10f;

	public bool antigrav;

	public bool isHelicopterRope;

	public GameObject ropeSegmentPrefab;

	public GameObject remoteSegmentPrefab;

	public ATTACHMENT attachmenState;

	public bool isClimbable;

	private readonly List<Transform> remoteColliderSegments = new List<Transform>();

	private readonly List<Transform> simulationSegments = new List<Transform>();

	[NonSerialized]
	public List<Character> charactersClimbing = new List<Character>();

	[NonSerialized]
	public RopeClimbingAPI climbingAPI;

	private Item itemSpool;

	private RopeBoneVisualizer ropeBoneVisualizer;

	private float segments;

	private RopeSpool spool;

	private Vector3 startAnchorOf2ndSegment;

	private float timeSinceRemoved;

	public bool creatorLeft;

	private RopeAnchor attachedToAnchor;

	public float Segments
	{
		get
		{
			return segments;
		}
		set
		{
			segments = Mathf.Clamp(value, 0f, (float)MaxSegments);
		}
	}

	public static int MaxSegments => 40;

	public int SegmentCount
	{
		get
		{
			if (((MonoBehaviourPun)this).photonView.IsMine)
			{
				return simulationSegments.Count;
			}
			return remoteColliderSegments.Count;
		}
	}

	public override void OnPlayerEnteredRoom(Player newPlayer)
	{
		((MonoBehaviourPunCallbacks)this).OnPlayerEnteredRoom(newPlayer);
		if (PhotonNetwork.IsMasterClient)
		{
			((MonoBehaviourPun)this).photonView.RPC("OnRejoinSyncRPC", newPlayer, new object[1] { attachmenState });
		}
	}

	[PunRPC]
	public void OnRejoinSyncRPC(ATTACHMENT attachmentState)
	{
		attachmenState = attachmentState;
	}

	private void Awake()
	{
		itemSpool = ((Component)this).GetComponentInParent<Item>();
		climbingAPI = ((Component)this).GetComponent<RopeClimbingAPI>();
		ropeBoneVisualizer = ((Component)this).GetComponentInChildren<RopeBoneVisualizer>();
	}

	private void Update()
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		isClimbable = attachmenState switch
		{
			ATTACHMENT.unattached => false, 
			ATTACHMENT.inSpool => false, 
			ATTACHMENT.anchored => true, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
		if (!((MonoBehaviourPun)this).photonView.IsMine || creatorLeft)
		{
			if (simulationSegments.Count > 0)
			{
				Clear();
			}
			return;
		}
		timeSinceRemoved += Time.deltaTime;
		int num = Mathf.Clamp(Mathf.FloorToInt(Segments), 1, int.MaxValue);
		if (simulationSegments.Count > num)
		{
			if (simulationSegments.Count > 1)
			{
				RemoveSegment();
			}
		}
		else if (simulationSegments.Count < num)
		{
			AddSegment();
		}
		if (simulationSegments.Count > 1)
		{
			float num2 = Segments % 1f;
			List<Transform> list = simulationSegments;
			ConfigurableJoint component = ((Component)list[list.Count - 1]).GetComponent<ConfigurableJoint>();
			Vector3 val = Vector3.Lerp(startAnchorOf2ndSegment, -ExtSwizzle.oxo(spacing), Mathf.Clamp01(timeSinceRemoved / slurpTime));
			((Joint)component).connectedAnchor = Vector3.Lerp(ExtSwizzle.oxo(spacing), val, num2);
			((Component)component).GetComponent<Collider>().enabled = true;
		}
	}

	private void FixedUpdate()
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (!((MonoBehaviourPun)this).photonView.IsMine || creatorLeft)
		{
			return;
		}
		if (antigrav)
		{
			foreach (Transform simulationSegment in simulationSegments)
			{
				((Component)simulationSegment).GetComponent<Rigidbody>().AddForce(-Physics.gravity * 2f, (ForceMode)5);
			}
			return;
		}
		foreach (Character item in charactersClimbing)
		{
			float ropePercent = item.data.ropePercent;
			((Component)climbingAPI.GetSegmentFromPercent(ropePercent)).GetComponent<Rigidbody>().AddForce(Vector3.down * climberGravity, (ForceMode)5);
		}
	}

	public override void OnEnable()
	{
		((MonoBehaviourPunCallbacks)this).OnEnable();
		PhotonNetwork.AddCallbackTarget((object)this);
	}

	public override void OnDisable()
	{
		((MonoBehaviourPunCallbacks)this).OnDisable();
		PhotonNetwork.RemoveCallbackTarget((object)this);
	}

	public List<Transform> GetRopeSegments()
	{
		if (((MonoBehaviourPun)this).photonView.IsMine)
		{
			return simulationSegments;
		}
		return remoteColliderSegments;
	}

	public bool IsActive()
	{
		bool result = true;
		if ((Object)(object)itemSpool != (Object)null && itemSpool.itemState != ItemState.Held)
		{
			result = false;
		}
		return result;
	}

	[PunRPC]
	public void Detach_Rpc(float segmentLength)
	{
		if ((Object)(object)spool != (Object)null)
		{
			spool.ropeInstance = null;
			spool.rope = null;
			spool.Segments = 0f;
			spool.ClearRope();
			if (((MonoBehaviourPun)this).photonView.IsMine)
			{
				Mathf.Approximately(segmentLength, segments);
			}
			if (((MonoBehaviourPunCallbacks)(object)this).HasAuthority())
			{
				spool.RopeFuel -= segmentLength;
			}
		}
		if (((MonoBehaviourPun)this).photonView.IsMine)
		{
			Object.DestroyImmediate((Object)(object)((Component)simulationSegments.First()).GetComponent<ConfigurableJoint>());
		}
		spool = null;
		attachmenState = ATTACHMENT.unattached;
		ropeBoneVisualizer.StartTransform = null;
	}

	public void OnOwnershipRequest(PhotonView targetView, Player requestingPlayer)
	{
	}

	public override void OnMasterClientSwitched(Player newMasterClient)
	{
		((MonoBehaviourPunCallbacks)this).OnMasterClientSwitched(newMasterClient);
		creatorLeft = true;
	}

	public void OnOwnershipTransfered(PhotonView targetView, Player previousOwner)
	{
		if (!((Object)(object)targetView != (Object)(object)((MonoBehaviourPun)this).photonView))
		{
			creatorLeft = true;
			if (attachmenState == ATTACHMENT.inSpool)
			{
				PhotonNetwork.Destroy(((MonoBehaviourPun)this).photonView);
			}
		}
	}

	public void OnOwnershipTransferFailed(PhotonView targetView, Player senderOfFailedRequest)
	{
	}

	[PunRPC]
	public void AttachToAnchor_Rpc(PhotonView anchorView, float ropeLength)
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)ropeBoneVisualizer == (Object)null)
		{
			ropeBoneVisualizer = ((Component)this).GetComponentInChildren<RopeBoneVisualizer>();
		}
		if (attachmenState == ATTACHMENT.inSpool)
		{
			Detach_Rpc(ropeLength);
		}
		attachmenState = ATTACHMENT.anchored;
		if (!((Component)anchorView).TryGetComponent<RopeAnchor>(ref attachedToAnchor))
		{
			Debug.LogWarning((object)(((Object)this).name + " doesn't have a RopeAnchor component. It's probably broken."), (Object)(object)this);
			return;
		}
		ropeBoneVisualizer.StartTransform = attachedToAnchor.anchorPoint;
		if (((MonoBehaviourPun)this).photonView.IsMine)
		{
			List<Transform> ropeSegments = GetRopeSegments();
			if (ropeSegments.Count > 0)
			{
				((Component)ropeSegments[0]).GetComponent<RopeSegment>().Tie(attachedToAnchor.anchorPoint.position);
			}
		}
	}

	public float GetLengthInMeters()
	{
		return GetLengthInMeters(GetRopeSegments().Count);
	}

	public static float GetLengthInMeters(float segmentCount)
	{
		return segmentCount * 0.25f;
	}

	[PunRPC]
	public void AttachToSpool_Rpc(PhotonView viewSpool)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		spool = ((Component)viewSpool).GetComponent<RopeSpool>();
		if (!((Object)(object)spool == (Object)null))
		{
			spool.ropeInstance = ((Component)this).gameObject;
			spool.rope = this;
			ropeBoneVisualizer.StartTransform = spool.ropeStart;
			((Component)this).transform.position = spool.ropeBase.position;
			((Component)this).transform.rotation = spool.ropeBase.rotation;
			attachmenState = ATTACHMENT.inSpool;
			Segments = 0f;
			Physics.SyncTransforms();
		}
	}

	public void AddSegment()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		bool flag = simulationSegments.Count == 0;
		Transform val = null;
		if (!flag)
		{
			val = simulationSegments[0];
		}
		Vector3 val2 = (flag ? ((Component)this).transform.position : ((Component)val).transform.position);
		Quaternion val3 = (flag ? ((Component)this).transform.rotation : ((Component)val).transform.rotation);
		GameObject val4 = Object.Instantiate<GameObject>(ropeSegmentPrefab, val2, val3, ((Component)this).transform);
		((Object)val4.gameObject).name = "RopeSegment: " + simulationSegments.Count;
		ConfigurableJoint component = val4.GetComponent<ConfigurableJoint>();
		if (flag)
		{
			((Joint)component).autoConfigureConnectedAnchor = true;
			if ((Object)(object)spool != (Object)null)
			{
				((Component)component).transform.position = spool.ropeBase.position;
				((Component)component).transform.rotation = spool.ropeBase.rotation;
				((Joint)component).autoConfigureConnectedAnchor = true;
				((Joint)component).connectedBody = spool.rig;
				component.angularXMotion = (ConfigurableJointMotion)1;
				SoftJointLimitSpring val5 = default;
				val5.spring = 35f;
				val5.damper = 45f;
				component.angularXLimitSpring = val5;
				val5 = default;
				val5.spring = 35f;
				val5.damper = 45f;
				component.angularYZLimitSpring = val5;
				component.angularZMotion = (ConfigurableJointMotion)1;
			}
		}
		else
		{
			((Joint)component).connectedBody = ((Component)val).GetComponent<Rigidbody>();
		}
		simulationSegments.Add(val4.transform);
		if (simulationSegments.Count > 2)
		{
			List<Transform> list = simulationSegments;
			Transform val6 = list[list.Count - 2];
			Rigidbody component2 = val4.GetComponent<Rigidbody>();
			ConfigurableJoint component3 = ((Component)val6).GetComponent<ConfigurableJoint>();
			((Joint)component3).connectedBody = component2;
			startAnchorOf2ndSegment = new Vector3(0f, 0f - spacing, 0f);
			((Joint)component3).connectedAnchor = startAnchorOf2ndSegment;
		}
	}

	private void RemoveSegment()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		List<Transform> list = simulationSegments;
		Transform val = list[list.Count - 1];
		List<Transform> list2 = simulationSegments;
		Transform val2 = list2[list2.Count - 2];
		Transform val3 = simulationSegments[0];
		Object.DestroyImmediate((Object)(object)((Component)val).gameObject);
		ExtCollections.RemoveLast<Transform>(simulationSegments);
		ConfigurableJoint component = ((Component)val2).GetComponent<ConfigurableJoint>();
		if (!((Object)(object)val2 == (Object)(object)val3))
		{
			timeSinceRemoved = 0f;
			((Joint)component).connectedBody = ((Component)val3).GetComponent<Rigidbody>();
			startAnchorOf2ndSegment = val3.InverseTransformPoint(((Component)component).transform.position);
			((Joint)component).connectedAnchor = startAnchorOf2ndSegment;
		}
	}

	public RopeSyncData GetSyncData()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		RopeSyncData result = new RopeSyncData
		{
			isVisible = isClimbable,
			segments = new RopeSyncData.SegmentData[simulationSegments.Count]
		};
		for (int i = 0; i < simulationSegments.Count; i++)
		{
			result.segments[i] = new RopeSyncData.SegmentData
			{
				position = float3.op_Implicit(simulationSegments[i].position),
				rotation = simulationSegments[i].rotation
			};
		}
		return result;
	}

	public void SetSyncData(RopeSyncData data)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		if (data.updateVisualizerManually)
		{
			ropeBoneVisualizer.ManuallyUpdateNextFrame = Optionable<bool>.Some(true);
		}
		if (creatorLeft)
		{
			return;
		}
		isClimbable = data.isVisible;
		int num = data.segments.Length;
		int count = remoteColliderSegments.Count;
		if (num < count)
		{
			int num2 = count - num;
			for (int i = 0; i < num2; i++)
			{
				List<Transform> list = remoteColliderSegments;
				Transform val = list[list.Count - 1];
				ExtCollections.RemoveLast<Transform>(remoteColliderSegments);
				Object.Destroy((Object)(object)((Component)val).gameObject);
			}
		}
		else if (num > count)
		{
			int num3 = num - count;
			for (int j = 0; j < num3; j++)
			{
				GameObject val2 = Object.Instantiate<GameObject>(remoteSegmentPrefab, Vector3.zero, Quaternion.identity, ((Component)this).transform);
				val2.GetComponent<RopeSegment>().rope = this;
				remoteColliderSegments.Add(val2.transform);
			}
		}
		if (num == remoteColliderSegments.Count)
		{
			for (int k = 0; k < data.segments.Length; k++)
			{
				remoteColliderSegments[k].position = float3.op_Implicit(data.segments[k].position);
				remoteColliderSegments[k].rotation = data.segments[k].rotation;
			}
			ropeBoneVisualizer.SetData(data);
		}
	}

	public float GetTotalLength()
	{
		return (float)SegmentCount * spacing;
	}

	public void Clear(bool alsoRemoveRemote = false)
	{
		if (simulationSegments.Count > 0)
		{
			for (int num = simulationSegments.Count - 1; num >= 0; num--)
			{
				Object.Destroy((Object)(object)((Component)simulationSegments[num]).gameObject);
			}
			simulationSegments.Clear();
		}
		if (alsoRemoveRemote)
		{
			for (int num2 = remoteColliderSegments.Count - 1; num2 >= 0; num2--)
			{
				Object.Destroy((Object)(object)((Component)remoteColliderSegments[num2]).gameObject);
			}
			remoteColliderSegments.Clear();
		}
	}

	public void AddCharacterClimbing(Character character)
	{
		charactersClimbing.Add(character);
	}

	public void RemoveCharacterClimbing(Character character)
	{
		charactersClimbing.Remove(character);
	}
}
