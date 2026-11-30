using System.Collections.Generic;
using UnityEngine;

public class RigCreator : MonoBehaviour
{
	[HideInInspector]
	public bool aboutToClear;

	public float springMultiplier = 1f;

	public List<RigPart> parts;

	public void StartClear()
	{
		aboutToClear = true;
	}

	public void ClearNo()
	{
		ClearStates();
	}

	public void ClearYes()
	{
		ClearStates();
		ClearDataAndRig();
	}

	public void AutoGenerate()
	{
		FindParts();
		GenerateData();
	}

	private void ClearStates()
	{
		aboutToClear = false;
	}

	private void GenerateData()
	{
		for (int i = 0; i < parts.Count; i++)
		{
			if (parts[i].justCreated)
			{
				InitPart(parts[i]);
			}
			else
			{
				ApplyPartData(parts[i]);
			}
			parts[i].justCreated = false;
		}
	}

	private void InitPart(RigPart part)
	{
		AutoGenerateCollidersForPart(part);
		AddRigidbodyToPart(part);
		AddJointToPart(part);
		AddBodyPartScript(part);
	}

	private void ApplyPartData(RigPart rigPart)
	{
		SyncCollidersFromData(rigPart);
		SyncRigidbodyFromData(rigPart);
		SyncJointFromData(rigPart);
		SyncBodypartScript(rigPart);
	}

	private void SyncBodypartScript(RigPart rigPart)
	{
		if (!Object.op_Implicit((Object)(object)((Component)rigPart.transform).GetComponent<Bodypart>()))
		{
			AddBodyPartScript(rigPart);
		}
	}

	private void SyncJointFromData(RigPart rigPart)
	{
		if ((Object)(object)rigPart.joint == (Object)null)
		{
			AddJointToPart(rigPart);
		}
	}

	private void SyncRigidbodyFromData(RigPart rigPart)
	{
		if ((Object)(object)rigPart.rig == (Object)null)
		{
			AddRigidbodyToPart(rigPart);
		}
	}

	private void AddRigidbodyToPart(RigPart rigPart)
	{
		Rigidbody val = ((Component)rigPart.transform).gameObject.AddComponent<Rigidbody>();
		val.mass = rigPart.mass;
		val.interpolation = (RigidbodyInterpolation)1;
		RigCreatorRigidbody rigCreatorRigidbody = ((Component)rigPart.transform).gameObject.AddComponent<RigCreatorRigidbody>();
		rigCreatorRigidbody.mass = rigPart.mass;
		rigPart.rig = val;
		rigPart.rigHandler = rigCreatorRigidbody;
	}

	private void SyncCollidersFromData(RigPart rigPart)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < rigPart.colliders.Count; i++)
		{
			if ((Object)(object)rigPart.colliders[i].colliderObject == (Object)null)
			{
				rigPart.colliders[i] = CreateColliderObject(rigPart.colliders[i].colliderPosition, rigPart.colliders[i].colliderRotation, rigPart.colliders[i].colliderScale, rigPart.transform, rigPart.colliders[i].height, rigPart.colliders[i].radius, isWorldSpace: false);
			}
		}
	}

	private RigCreatorColliderData CreateColliderObject(Vector3 position, Quaternion rotation, Vector3 scale, Transform parent, float height, float radius, bool isWorldSpace = true)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject("RigCollider");
		if (isWorldSpace)
		{
			val.transform.position = position;
			val.transform.rotation = rotation;
		}
		val.transform.SetParent(parent);
		if (!isWorldSpace)
		{
			val.transform.localPosition = position;
			val.transform.localRotation = rotation;
			val.transform.localScale = scale;
		}
		CapsuleCollider val2 = val.AddComponent<CapsuleCollider>();
		val2.direction = 2;
		val2.radius = radius;
		val2.height = height;
		RigCreatorColliderData rigCreatorColliderData = new RigCreatorColliderData
		{
			colliderPosition = ((Component)val2).transform.position,
			colliderRotation = ((Component)val2).transform.rotation,
			colliderScale = ((Component)val2).transform.localScale,
			radius = val2.radius,
			height = val2.height
		};
		RigCreatorCollider colliderObject = val.AddComponent<RigCreatorCollider>();
		rigCreatorColliderData.colliderObject = colliderObject;
		return rigCreatorColliderData;
	}

	private void AddBodyPartScript(RigPart rigPart)
	{
		((Component)rigPart.transform).gameObject.AddComponent<Bodypart>().InitBodypart(rigPart.partType);
	}

	private void AddJointToPart(RigPart rigPart)
	{
		Rigidbody componentInParent = ((Component)rigPart.transform.parent).GetComponentInParent<Rigidbody>();
		if (Object.op_Implicit((Object)(object)componentInParent))
		{
			ConfigurableJoint joint = SpawnJoint(rigPart.rig, componentInParent, rigPart.spring);
			rigPart.joint = joint;
			rigPart.jointHandler = ((Component)rigPart.transform).gameObject.AddComponent<RigCreatorJoint>();
			rigPart.jointHandler.spring = rigPart.spring;
			rigPart.jointHandler.SetSpring(rigPart.spring);
		}
	}

	internal ConfigurableJoint SpawnJoint(Rigidbody ownRig, Rigidbody otherRig, float spring)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		ConfigurableJoint val = ((Component)ownRig).gameObject.AddComponent<ConfigurableJoint>();
		SoftJointLimit val2 = val.lowAngularXLimit;
		val2.limit = -177f;
		val.lowAngularXLimit = val2;
		val2 = val.highAngularXLimit;
		val2.limit = 177f;
		val.highAngularXLimit = val2;
		val2 = val.angularYLimit;
		val2.limit = 177f;
		val.angularYLimit = val2;
		val2 = val.angularZLimit;
		val2.limit = 177f;
		val.angularZLimit = val2;
		val.angularXMotion = (ConfigurableJointMotion)1;
		val.angularYMotion = (ConfigurableJointMotion)1;
		val.angularZMotion = (ConfigurableJointMotion)1;
		val.xMotion = (ConfigurableJointMotion)0;
		val.yMotion = (ConfigurableJointMotion)0;
		val.zMotion = (ConfigurableJointMotion)0;
		val.projectionMode = (JointProjectionMode)1;
		((Joint)val).connectedBody = otherRig;
		return val;
	}

	private void AutoGenerateCollidersForPart(RigPart rigPart)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		Transform val = null;
		float num = 0f;
		for (int num2 = rigPart.transform.childCount - 1; num2 >= 0; num2--)
		{
			float num3 = Vector3.Distance(rigPart.transform.GetChild(num2).position, rigPart.transform.position);
			if (num3 > num)
			{
				num = num3;
				val = rigPart.transform.GetChild(num2);
			}
		}
		Vector3 position = Vector3.Lerp(rigPart.transform.position, val.position, 0.5f);
		Quaternion rotation = Quaternion.LookRotation(val.position - rigPart.transform.position);
		float height = Vector3.Distance(val.position, rigPart.transform.position);
		rigPart.colliders.Add(CreateColliderObject(position, rotation, Vector3.one, rigPart.transform, height, 0.1f));
	}

	private void FindParts()
	{
		for (int i = 0; i < 179; i++)
		{
			BodypartType bodypartType;
			if (Contains((BodypartType)i))
			{
				bodypartType = (BodypartType)i;
				Transform val = HelperFunctions.FindChildRecursive(bodypartType.ToString(), ((Component)this).transform);
				if (Object.op_Implicit((Object)(object)val))
				{
					GetPartFromPartType((BodypartType)i).transform = val;
				}
				continue;
			}
			bodypartType = (BodypartType)i;
			Transform val2 = HelperFunctions.FindChildRecursive(bodypartType.ToString(), ((Component)this).transform);
			if (Object.op_Implicit((Object)(object)val2))
			{
				RigPart rigPart = new RigPart();
				rigPart.transform = val2;
				rigPart.partType = (BodypartType)i;
				rigPart.justCreated = true;
				parts.Add(rigPart);
			}
		}
	}

	private RigPart GetPartFromPartType(BodypartType partType)
	{
		for (int i = 0; i < parts.Count; i++)
		{
			if (parts[i].partType == partType)
			{
				return parts[i];
			}
		}
		return null;
	}

	private bool Contains(BodypartType targetType)
	{
		for (int i = 0; i < parts.Count; i++)
		{
			if (parts[i].partType == targetType)
			{
				return true;
			}
		}
		return false;
	}

	private void ClearDataAndRig()
	{
		for (int num = parts.Count - 1; num >= 0; num--)
		{
			for (int num2 = parts[num].colliders.Count - 1; num2 >= 0; num2--)
			{
				Object.DestroyImmediate((Object)(object)((Component)parts[num].colliders[num2].colliderObject).gameObject);
			}
			parts[num].colliders.Clear();
			Bodypart component = ((Component)parts[num].transform).GetComponent<Bodypart>();
			if (Object.op_Implicit((Object)(object)component))
			{
				Object.DestroyImmediate((Object)(object)component);
			}
			Object.DestroyImmediate((Object)(object)parts[num].joint);
			if (Object.op_Implicit((Object)(object)parts[num].jointHandler))
			{
				Object.DestroyImmediate((Object)(object)parts[num].jointHandler);
			}
			Object.DestroyImmediate((Object)(object)parts[num].rig);
			Object.DestroyImmediate((Object)(object)parts[num].rigHandler);
		}
		parts.Clear();
	}

	private RigPart GetPartFromJointObject(RigCreatorJoint jointObject)
	{
		for (int i = 0; i < parts.Count; i++)
		{
			if ((Object)(object)parts[i].jointHandler == (Object)(object)jointObject)
			{
				return parts[i];
			}
		}
		return null;
	}

	private RigPart GetPartFromRigObject(RigCreatorRigidbody rigObject)
	{
		for (int i = 0; i < parts.Count; i++)
		{
			if ((Object)(object)parts[i].rigHandler == (Object)(object)rigObject)
			{
				return parts[i];
			}
		}
		return null;
	}

	private RigPart GetPartFromColliderObject(RigCreatorCollider colliderObject)
	{
		for (int i = 0; i < parts.Count; i++)
		{
			for (int num = parts[i].colliders.Count - 1; num >= 0; num--)
			{
				if ((Object)(object)parts[i].colliders[num].colliderObject == (Object)(object)colliderObject)
				{
					return parts[i];
				}
			}
		}
		return null;
	}

	private RigCreatorColliderData GetColliderDataFromColliderObject(RigCreatorCollider colliderObject)
	{
		for (int i = 0; i < parts.Count; i++)
		{
			for (int num = parts[i].colliders.Count - 1; num >= 0; num--)
			{
				if ((Object)(object)parts[i].colliders[num].colliderObject == (Object)(object)colliderObject)
				{
					return parts[i].colliders[num];
				}
			}
		}
		return null;
	}

	internal void RemoveCollider(RigCreatorCollider rigCreatorCollider)
	{
		RigCreatorColliderData colliderDataFromColliderObject = GetColliderDataFromColliderObject(rigCreatorCollider);
		if (colliderDataFromColliderObject != null)
		{
			GetPartFromColliderObject(rigCreatorCollider)?.colliders.Remove(colliderDataFromColliderObject);
		}
	}

	internal void ColliderChanged(RigCreatorCollider rigCreatorCollider, Vector3 localPosition, Quaternion localRotation, Vector3 localScale, float height, float radius)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		RigCreatorColliderData rigCreatorColliderData = GetColliderDataFromColliderObject(rigCreatorCollider);
		if (rigCreatorColliderData == null)
		{
			RigPart rigPart = GetPartFromColliderObject(rigCreatorCollider);
			if (rigPart == null)
			{
				rigPart = FindPartFromName(((Object)((Component)rigCreatorCollider).transform.parent).name);
			}
			if (rigPart == null)
			{
				return;
			}
			rigCreatorColliderData = new RigCreatorColliderData();
			rigCreatorColliderData.colliderObject = rigCreatorCollider;
			rigPart.colliders.Add(rigCreatorColliderData);
		}
		rigCreatorColliderData.colliderPosition = localPosition;
		rigCreatorColliderData.colliderRotation = localRotation;
		rigCreatorColliderData.colliderScale = localScale;
		rigCreatorColliderData.height = height;
		rigCreatorColliderData.radius = radius;
	}

	internal void RigidbodyChanged(RigCreatorRigidbody rigObject, float mass)
	{
		GetPartFromRigObject(rigObject).mass = mass;
	}

	internal void JointChanged(RigCreatorJoint jointObject, float spring)
	{
		GetPartFromJointObject(jointObject).spring = spring;
	}

	private RigPart FindPartFromName(string targetName)
	{
		for (int i = 0; i < parts.Count; i++)
		{
			if (parts[i].partType.ToString() == targetName)
			{
				return parts[i];
			}
		}
		return null;
	}
}
