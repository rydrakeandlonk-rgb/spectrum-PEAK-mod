using System;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;
using Zorro.Core;
using pworld.Scripts.Extensions;

public class JungleVine : CustomSpawnCondition, IInteractible
{
	public enum ColliderType
	{
		Capsule,
		Box
	}

	private bool _hasInitializedWrong;

	public float minDist = 25f;

	public float maxDist = 50f;

	public float maxHeightDifference = 100f;

	public float normalYMult = 1f;

	public float minDown = 5f;

	public float maxDown = 30f;

	public float meshLength = 40f;

	public int vineType;

	public float colliderOffset;

	public ColliderType colliderType;

	public Transform colliderTransform;

	public Vector2 boxShape = Vector2.one;

	public PhotonView photonView;

	public Transform connectTo;

	private const int segments = 50;

	private float totalLength;

	public Transform hangCenter;

	public Material[] bannedMaterial;

	public GameObject startPoint;

	public GameObject endcap;

	public string displayName;

	public bool connectsPlatforms;

	public TreePlatform startTreePlatform;

	public TreePlatform endTreePlatform;

	public Transform colliderRoot;

	public float Length => totalLength;

	private void Awake()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		totalLength = 0f;
		photonView = ((Component)this).GetComponent<PhotonView>();
		if ((Object)(object)colliderRoot == (Object)null)
		{
			colliderRoot = new GameObject("ColliderRoot").transform;
			colliderRoot.parent = ((Component)this).transform;
			colliderRoot.localPosition = Vector3.zero;
			colliderRoot.localRotation = Quaternion.identity;
		}
	}

	private void Start()
	{
		SetRendererBounds();
	}

	public void OnDrawGizmosSelected()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.red;
		Gizmos.DrawSphere(((Component)this).transform.position + ((Component)this).transform.forward * maxDist, 0.5f);
		MeshRenderer componentInChildren = ((Component)this).GetComponentInChildren<MeshRenderer>();
		Bounds bounds = ((Renderer)componentInChildren).bounds;
		Vector3 center = bounds.center;
		bounds = ((Renderer)componentInChildren).bounds;
		Gizmos.DrawWireCube(center, bounds.size);
	}

	public bool IsInteractible(Character interactor)
	{
		bool flag = colliderType == ColliderType.Capsule;
		if (interactor.data.isVineClimbing)
		{
			flag = flag && (Object)(object)interactor.data.heldVine != (Object)(object)this;
		}
		if (interactor.OutOfStamina())
		{
			return false;
		}
		return flag;
	}

	public void Interact(Character interactor)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (interactor.refs.vineClimbing.canInteractVine)
		{
			interactor.refs.items.EquipSlot(Optionable<byte>.None);
			int closestChild = GetClosestChild(interactor.Center);
			((Component)interactor).GetComponent<PhotonView>().RPC("GrabVineRpc", (RpcTarget)0, new object[2]
			{
				((Component)this).GetComponent<PhotonView>(),
				closestChild
			});
		}
	}

	public void HoverEnter()
	{
	}

	public void HoverExit()
	{
	}

	public Vector3 Center()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ((Component)this).transform.position;
	}

	public Transform GetTransform()
	{
		return ((Component)this).transform;
	}

	public string GetInteractionText()
	{
		return LocalizedText.GetText("GRAB");
	}

	public string GetName()
	{
		return LocalizedText.GetText(displayName);
	}

	public void PickTreePlatforms(List<TreePlatform> treePlatformList)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		List<TreePlatform> list = new List<TreePlatform>(treePlatformList);
		int num = 50;
		while (list.Count >= 2 && !Object.op_Implicit((Object)(object)startTreePlatform) && num > 0)
		{
			int index = Random.Range(0, list.Count);
			startTreePlatform = list[index];
			num--;
		}
		if ((Object)(object)startTreePlatform == (Object)null)
		{
			Object.DestroyImmediate((Object)(object)((Component)this).gameObject);
			return;
		}
		List<TreePlatform> list2 = new List<TreePlatform>(treePlatformList);
		list2.Remove(startTreePlatform);
		for (int num2 = list2.Count - 1; num2 >= 0; num2--)
		{
			float num3 = Vector3.Distance(((Component)list2[num2]).transform.position, ((Component)startTreePlatform).transform.position);
			if (list2[num2].connectedPlatforms.Contains(startTreePlatform))
			{
				list2.RemoveAt(num2);
			}
			else if (num3 < minDist || num3 > maxDist)
			{
				list2.RemoveAt(num2);
			}
			else if (Mathf.Abs(((Component)list2[num2]).transform.position.y - ((Component)startTreePlatform).transform.position.y) > maxHeightDifference)
			{
				list2.RemoveAt(num2);
			}
		}
		if (list2.Count == 0)
		{
			if (!ConfigVine(((Component)this).transform.position))
			{
				Object.DestroyImmediate((Object)(object)((Component)this).gameObject);
			}
			return;
		}
		int index2 = Random.Range(0, list2.Count);
		endTreePlatform = list2[index2];
		startTreePlatform.connectedPlatforms.Add(endTreePlatform);
		endTreePlatform.connectedPlatforms.Add(startTreePlatform);
		if (!ConfigVine(((Component)this).transform.position))
		{
			Object.DestroyImmediate((Object)(object)((Component)this).gameObject);
		}
	}

	public override bool CheckCondition(PropSpawner.SpawnData data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = data.normal;
		val.y *= normalYMult;
		val = val.normalized;
		RaycastHit val2 = HelperFunctions.LineCheck(((Component)this).transform.position + val * 0.02f, ((Component)this).transform.position + val * maxDist, HelperFunctions.LayerType.TerrainMap, 0f, (QueryTriggerInteraction)1);
		if (!Object.op_Implicit((Object)(object)val2.transform))
		{
			return false;
		}
		if (val2.distance < minDist)
		{
			return false;
		}
		if (Mathf.Abs(val2.point.y - ((Component)this).transform.position.y) > maxHeightDifference)
		{
			return false;
		}
		bool flag = ConfigVine(val2.point);
		if (flag && Object.op_Implicit((Object)(object)startPoint))
		{
			startPoint.transform.forward = data.hit.normal;
		}
		if (flag && Object.op_Implicit((Object)(object)endcap))
		{
			endcap.transform.position = val2.point;
			endcap.transform.forward = val2.normal;
		}
		BreakableBridge breakableBridge = default;
		if (flag && ((Component)this).TryGetComponent<BreakableBridge>(ref breakableBridge))
		{
			breakableBridge.AddCollisionModifiers();
		}
		return flag;
	}

	public static bool CheckVinePath(Vector3 from, Vector3 to, float hang, out Vector3 mid, float radius = 0f)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		mid = Vector3.Lerp(from, to, 0.5f);
		mid.y += hang;
		for (int i = 0; i < 50; i++)
		{
			float num = (float)i / 49f;
			Vector3 to2 = BezierCurve.QuadraticBezier(from, mid, to, num);
			if (i < 49)
			{
				RaycastHit val = HelperFunctions.LineCheck(from, to2, HelperFunctions.LayerType.TerrainMap, radius, (QueryTriggerInteraction)1);
				if (Object.op_Implicit((Object)(object)val.transform))
				{
					return false;
				}
			}
		}
		return true;
	}

	[PunRPC]
	public void ForceBuildVine_RPC(Vector3 from, Vector3 to, float hang, Vector3 mid)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		ForceBuildVine(from, to, hang, mid);
	}

	public void ForceBuildVine(Vector3 from, Vector3 to, float hang, Vector3 mid)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected Obj, but got Unknown
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)colliderRoot == (Object)null)
		{
			colliderRoot = new GameObject("ColliderRoot").transform;
			colliderRoot.parent = ((Component)this).transform;
			colliderRoot.localPosition = Vector3.zero;
			colliderRoot.localRotation = Quaternion.identity;
		}
		ExtTransform.KillAllChildren(colliderRoot, true, false, false);
		float num = Vector3.Distance(from, to) / meshLength;
		Renderer componentInChildren = ((Component)this).GetComponentInChildren<Renderer>();
		componentInChildren.material.SetFloat("_Hang", hang);
		if ((Object)(object)hangCenter != (Object)null)
		{
			hangCenter.position = BezierCurve.QuadraticBezier(from, mid, to, 0.5f);
		}
		Vector3 val = from;
		for (int i = 0; i < 50; i++)
		{
			float num2 = (float)i / 49f;
			Vector3 val2 = BezierCurve.QuadraticBezier(from, mid, to, num2);
			GameObject val3 = new GameObject("Collider");
			if (connectsPlatforms)
			{
				val3.tag = "Wood";
			}
			val3.transform.parent = colliderRoot;
			if (colliderType == ColliderType.Capsule)
			{
				CapsuleCollider val4 = val3.AddComponent<CapsuleCollider>();
				val4.radius = 0.25f;
				val4.height = Vector3.Distance(val, val2) + 0.5f;
				((Collider)val4).isTrigger = true;
			}
			else
			{
				val3.AddComponent<BoxCollider>().size = new Vector3(boxShape.x * num, Vector3.Distance(val, val2) + 0.5f, boxShape.y);
			}
			val3.transform.rotation = HelperFunctions.GetRotationWithUp(Vector3.down, val2 - val);
			val3.transform.position = val2 - Vector3.down * colliderOffset;
			val3.gameObject.layer = 21;
			val = val2;
		}
		if (connectsPlatforms)
		{
			Object.DestroyImmediate((Object)(object)((Component)colliderRoot.GetChild(0)).gameObject);
			Object.DestroyImmediate((Object)(object)((Component)colliderRoot.GetChild(colliderRoot.childCount - 1)).gameObject);
		}
		Transform val5 = ((Component)this).transform.Find("Mesh");
		((Component)val5).transform.rotation = Quaternion.LookRotation(to - from);
		((Component)val5).transform.localScale = Vector3.one * num;
		if (num < 0.5f)
		{
			componentInChildren.material.SetFloat("_LengthScale", num * 2f);
		}
		SetRendererBounds();
	}

	public bool ConfigVine(Vector3 to)
	{
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		ExtCollections.KillAllGameObjects<Collider>((IEnumerable<Collider>)((Component)this).GetComponentsInChildren<Collider>(), true);
		float hang = Random.Range(0f - maxDown, 0f - minDown);
		float radius = 0f;
		if (Object.op_Implicit((Object)(object)startTreePlatform) && Object.op_Implicit((Object)(object)endTreePlatform))
		{
			Vector3 val = ((Component)endTreePlatform).transform.position - ((Component)startTreePlatform).transform.position;
			val.y = 0f;
			val = val.normalized * 8f;
			((Component)this).transform.position = ((Component)startTreePlatform).transform.position + val;
			to = ((Component)endTreePlatform).transform.position - val;
		}
		else if (Object.op_Implicit((Object)(object)startTreePlatform))
		{
			Vector3 onUnitSphere = Random.onUnitSphere;
			Vector3 normalized = onUnitSphere.normalized;
			normalized.y = Random.Range(-0.5f, 0.5f);
			RaycastHit val2 = HelperFunctions.LineCheck(((Component)startTreePlatform).transform.position + normalized * 8f, ((Component)startTreePlatform).transform.position + normalized * maxDist, HelperFunctions.LayerType.TerrainMap, 0f, (QueryTriggerInteraction)1);
			if (!Object.op_Implicit((Object)(object)val2.transform) || (Object.op_Implicit((Object)(object)((Component)val2.transform).gameObject.GetComponent<MeshRenderer>()) && !((Object)(object)((Renderer)((Component)val2.transform).gameObject.GetComponent<MeshRenderer>()).sharedMaterial != (Object)(object)bannedMaterial[0])) || ((Component)val2.transform).gameObject.CompareTag("Redwood") || !(Vector3.Distance(val2.point, ((Component)startTreePlatform).transform.position) > minDist))
			{
				return false;
			}
			Vector3 point = val2.point;
			Vector3 val3 = point - ((Component)startTreePlatform).transform.position;
			val3.y = 0f;
			val3 = val3.normalized * 8f;
			((Component)this).transform.position = ((Component)startTreePlatform).transform.position + val3;
			to = point;
		}
		Vector3 position = ((Component)this).transform.position;
		if (connectsPlatforms && Vector3.Angle(to - position, Vector3.up) < 45f)
		{
			return false;
		}
		if (!CheckVinePath(position, to, hang, out var mid, radius))
		{
			return false;
		}
		ForceBuildVine(position, to, hang, mid);
		return true;
	}

	public void ConnectDebug()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		ConfigVine(((Component)connectTo).transform.position);
	}

	private void SetRendererBounds()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = ((Component)this).transform.position;
		Vector3 val2 = ((Component)this).transform.position;
		if ((Object)(object)colliderRoot != (Object)null)
		{
			totalLength = 0f;
			for (int i = 0; i < Mathf.Min(((Component)colliderRoot).transform.childCount, 50); i++)
			{
				Vector3 position = ((Component)((Component)colliderRoot).transform.GetChild(i)).transform.position;
				totalLength += Vector3.Distance(val, position);
				val = position;
				if (position.y < val2.y)
				{
					val2 = position;
				}
			}
		}
		Renderer componentInChildren = ((Component)this).GetComponentInChildren<Renderer>();
		Bounds localBounds = componentInChildren.localBounds;
		localBounds.Encapsulate(((Component)componentInChildren).transform.InverseTransformPoint(val2));
		componentInChildren.localBounds = localBounds;
	}

	public float LengthFactor()
	{
		if (Mathf.Approximately(0f, totalLength))
		{
			if (!_hasInitializedWrong)
			{
				_hasInitializedWrong = true;
			}
			return 0f;
		}
		return 1f / totalLength;
	}

	public float GetPercentFromSegmentIndex(int segmentIndex)
	{
		return (float)segmentIndex / 49f;
	}

	public int GetIndexFromPercentage(float percent)
	{
		return Mathf.RoundToInt(Mathf.Lerp(0f, 49f, percent));
	}

	internal Vector3 GetDir(Vector3 facingDirection, Vector3 up)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (Vector3.Angle(facingDirection, up) > 90f)
		{
			up *= -1f;
		}
		return up;
	}

	public float GetVineVel(Vector3 vel, float percent)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		int indexFromPercentage = GetIndexFromPercentage(percent);
		Vector3 up = ((Component)colliderRoot).transform.GetChild(indexFromPercentage).up;
		Vector3 dir = GetDir(vel, up);
		float num = ((Vector3.Angle(vel, up) > 90f) ? (-1f) : 1f);
		Vector3 val = Vector3.Project(vel, up);
		return num * val.magnitude * Mathf.InverseLerp(0f, -0.5f, dir.y);
	}

	public float GetSign(Vector3 dir, float percent)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Vector3 up = ((Component)colliderRoot).transform.GetChild(GetIndexFromPercentage(percent)).up;
		float result = 1f;
		if (Vector3.Angle(dir, up) > 90f)
		{
			result = -1f;
		}
		return result;
	}

	public Vector3 GetUp(float percent)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = ((Component)colliderRoot).transform.GetChild(GetIndexFromPercentage(percent)).up;
		if (Vector3.Angle(Vector3.up, val) > 90f)
		{
			val *= -1f;
		}
		return val;
	}

	public float UpMult(float percent)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Vector3 up = ((Component)colliderRoot).transform.GetChild(GetIndexFromPercentage(percent)).up;
		return (Vector3.Angle(Vector3.up, up) < 90f) ? 1 : (-1);
	}

	public Vector3 GetPosition(float percent, int clampFromBottom = 0, int clampFromTop = 0)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		int childCount = ((Component)colliderRoot).transform.childCount;
		if (childCount != 50 && !_hasInitializedWrong)
		{
			_hasInitializedWrong = true;
		}
		float num = Mathf.Clamp01(percent) * (float)(childCount - 1);
		int value = Mathf.FloorToInt(num);
		int max = childCount - clampFromTop - 2;
		int num2 = Math.Clamp(value, clampFromBottom, max);
		int num3 = num2 + 1;
		float num4 = Mathf.Clamp01(num - (float)num2);
		Vector3 position = ((Component)colliderRoot).transform.GetChild(num2).position;
		Vector3 position2 = ((Component)colliderRoot).transform.GetChild(num3).position;
		return Vector3.Lerp(position, position2, num4);
	}

	private int GetClosestChild(Vector3 center)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		float num = float.MaxValue;
		int num2 = -1;
		for (int i = 0; i < ((Component)colliderRoot).transform.childCount; i++)
		{
			float num3 = Vector3.Distance(center, ((Component)colliderRoot).transform.GetChild(i).position);
			if (num3 < num)
			{
				num = num3;
				num2 = i;
			}
		}
		if (num2 == -1)
		{
			_ = _hasInitializedWrong;
		}
		return num2;
	}

	public JungleVine()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
	}
}
