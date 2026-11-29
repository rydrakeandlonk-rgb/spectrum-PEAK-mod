using System;
using System.Collections.Generic;
using Sirenix.Utilities;
using Unity.Collections;
using UnityEngine;

public class HelperFunctions : MonoBehaviour
{
	public enum LayerType
	{
		AllPhysical,
		TerrainMap,
		Terrain,
		Map,
		Default,
		AllPhysicalExceptCharacter,
		CharacterAndDefault,
		AllPhysicalExceptDefault
	}

	public static LayerMask AllPhysical = LayerMask.op_Implicit(LayerMask.GetMask(new string[5] { "Terrain", "Map", "Default", "Character", "Rope" }));

	public static LayerMask AllPhysicalExceptCharacter = LayerMask.op_Implicit(LayerMask.GetMask(new string[4] { "Terrain", "Map", "Default", "Rope" }));

	public static LayerMask AllPhysicalExceptDefault = LayerMask.op_Implicit(LayerMask.GetMask(new string[4] { "Terrain", "Map", "Character", "Rope" }));

	public static LayerMask terrainMapMask = LayerMask.op_Implicit(LayerMask.GetMask(new string[2] { "Terrain", "Map" }));

	public static LayerMask terrainMask = LayerMask.op_Implicit(LayerMask.GetMask(new string[1] { "Terrain" }));

	public static LayerMask MapMask = LayerMask.op_Implicit(LayerMask.GetMask(new string[1] { "Map" }));

	public static LayerMask DefaultMask = LayerMask.op_Implicit(LayerMask.GetMask(new string[1] { "Default" }));

	public static LayerMask CharacterAndDefaultMask = LayerMask.op_Implicit(LayerMask.GetMask(new string[2] { "Character", "Default" }));

	public static LayerMask CharacterMask = LayerMask.op_Implicit(LayerMask.GetMask(new string[1] { "Character" }));

	internal static Terrain GetTerrain(Vector3 center)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		RaycastHit val = LineCheck(center + Vector3.up * 1000f, center - Vector3.up * 1000f, LayerType.Terrain, 0f, (QueryTriggerInteraction)1);
		if (Object.op_Implicit((Object)(object)val.transform))
		{
			return ((Component)val.transform).GetComponent<Terrain>();
		}
		return null;
	}

	public static LayerMask GetMask(LayerType layerType)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		return layerType switch
		{
			LayerType.AllPhysical => AllPhysical, 
			LayerType.TerrainMap => terrainMapMask, 
			LayerType.Terrain => terrainMask, 
			LayerType.Default => DefaultMask, 
			LayerType.AllPhysicalExceptCharacter => AllPhysicalExceptCharacter, 
			LayerType.Map => MapMask, 
			LayerType.CharacterAndDefault => CharacterAndDefaultMask, 
			LayerType.AllPhysicalExceptDefault => AllPhysicalExceptDefault, 
			_ => MapMask, 
		};
	}

	public static Vector3 GetGroundPos(Vector3 from, LayerType layerType, float radius = 0f)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		Vector3 result = from;
		RaycastHit val = LineCheck(from, from + Vector3.down * 10000f, layerType, radius, (QueryTriggerInteraction)1);
		if (Object.op_Implicit((Object)(object)val.transform))
		{
			result = val.point;
		}
		return result;
	}

	public static RaycastHit GetGroundPosRaycast(Vector3 from, LayerType layerType, float radius = 0f)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		return LineCheck(from, from + Vector3.down * 10000f, layerType, radius, (QueryTriggerInteraction)1);
	}

	internal static GameObject InstantiatePrefab(GameObject sourceObj, Vector3 pos, Quaternion rot, Transform parent)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = InstantiatePrefab(sourceObj, parent);
		val.transform.position = pos;
		val.transform.rotation = rot;
		return val;
	}

	internal static GameObject InstantiatePrefab(GameObject sourceObj, Transform parent)
	{
		GameObject result = null;
		if (!Application.isEditor)
		{
			result = Object.Instantiate<GameObject>(sourceObj, parent);
		}
		return result;
	}

	public static RaycastHit GetGroundPosRaycast(Vector3 from, LayerType layerType, Vector3 gravityDir, float radius = 0f)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		return LineCheck(from, from + gravityDir * 10000f, layerType, radius, (QueryTriggerInteraction)1);
	}

	public static RaycastHit LineCheck(Vector3 from, Vector3 to, LayerType layerType, float radius = 0f, QueryTriggerInteraction triggerInteraction = (QueryTriggerInteraction)1)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		RaycastHit result = default;
		Ray val = new Ray(from, to - from);
		if (radius == 0f)
		{
			Physics.Raycast(val, ref result, Vector3.Distance(from, to), LayerMask.op_Implicit(GetMask(layerType)));
		}
		else
		{
			Physics.SphereCast(val, radius, ref result, Vector3.Distance(from, to), LayerMask.op_Implicit(GetMask(layerType)));
		}
		return result;
	}

	public static int LineCheckAll(Vector3 from, Vector3 to, LayerType layerType, RaycastHit[] hitCache, float radius = 0f, QueryTriggerInteraction triggerInteraction = (QueryTriggerInteraction)1)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (radius == 0f)
		{
			return Physics.RaycastNonAlloc(from, to - from, hitCache, Vector3.Distance(from, to), LayerMask.op_Implicit(GetMask(layerType)), triggerInteraction);
		}
		return Physics.SphereCastNonAlloc(from, radius, to - from, hitCache, Vector3.Distance(from, to), LayerMask.op_Implicit(GetMask(layerType)), triggerInteraction);
	}

	public static RaycastHit LineCheckIgnoreItem(Vector3 from, Vector3 to, LayerType layerType, RaycastHit[] hitCache, Item ignoreItem)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		RaycastHit result = default;
		int num = Physics.RaycastNonAlloc(from, to - from, hitCache, Vector3.Distance(from, to), LayerMask.op_Implicit(GetMask(layerType)));
		for (int i = 0; i < num; i++)
		{
			RaycastHit val = hitCache[i];
			if (Object.op_Implicit((Object)(object)val.collider) && (!Item.TryGetItemFromCollider(val.collider, out var result2) || !Object.op_Implicit((Object)(object)result2) || !((Object)(object)result2 == (Object)(object)ignoreItem)) && ((Object)(object)result.collider == (Object)null || result.distance > val.distance))
			{
				result = val;
			}
		}
		return result;
	}

	internal static ConfigurableJoint AttachPositionJoint(Rigidbody rig1, Rigidbody rig2, bool useCustomConnection = false, Vector3 customConnectionPoint = default(Vector3))
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		ConfigurableJoint val = ((Component)rig1).gameObject.AddComponent<ConfigurableJoint>();
		val.xMotion = (ConfigurableJointMotion)0;
		val.yMotion = (ConfigurableJointMotion)0;
		val.zMotion = (ConfigurableJointMotion)0;
		val.projectionMode = (JointProjectionMode)1;
		((Joint)val).anchor = ((!useCustomConnection) ? ((Component)rig1).transform.InverseTransformPoint(rig2.position) : ((Component)rig1).transform.InverseTransformPoint(customConnectionPoint));
		((Joint)val).enableCollision = false;
		((Joint)val).connectedBody = rig2;
		return val;
	}

	internal static Joint AttachFixedJoint(Rigidbody rig1, Rigidbody rig2)
	{
		FixedJoint val = ((Component)rig1).gameObject.AddComponent<FixedJoint>();
		((Joint)val).enableCollision = false;
		((Joint)val).connectedBody = rig2;
		return (Joint)(object)val;
	}

	internal static Vector3 RandomOnFlatCircle()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		Vector2 insideUnitCircle = Random.insideUnitCircle;
		return new Vector3(insideUnitCircle.x, 0f, insideUnitCircle.y);
	}

	internal static void DestroyAll(Object[] objects)
	{
		for (int num = objects.Length - 1; num >= 0; num--)
		{
			Object.Destroy(objects[num]);
		}
	}

	internal static Vector3 EulerToLook(Vector2 euler)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		return new Vector3(euler.y, 0f - euler.x, 0f);
	}

	internal static Vector3 LookToEuler(Vector2 lookRotationValues)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		return new Vector3(0f - lookRotationValues.y, lookRotationValues.x, 0f);
	}

	internal static Vector3 LookToDirection(Vector3 look, Vector3 targetDir)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return EulerToDirection(LookToEuler(Vector2.op_Implicit(look)), targetDir);
	}

	internal static Vector3 EulerToDirection(Vector3 euler, Vector3 targetDir)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return Quaternion.Euler(euler) * targetDir;
	}

	internal static Vector3 DirectionToEuler(Vector3 dir)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		Quaternion val = Quaternion.LookRotation(dir, Vector3.up);
		return val.eulerAngles;
	}

	internal static Vector3 DirectionToLook(Vector3 dir)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = DirectionToEuler(dir);
		while (val.x > 180f)
		{
			val.x -= 360f;
		}
		return EulerToLook(Vector2.op_Implicit(val));
	}

	internal static Vector3 GroundDirection(Vector3 planeNormal, Vector3 sideDirection)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return -Vector3.Cross(sideDirection, planeNormal);
	}

	internal static Vector3 SeparateClamps(Vector3 rotationError, float clamp)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		rotationError.x = Mathf.Clamp(rotationError.x, 0f - clamp, clamp);
		rotationError.y = Mathf.Clamp(rotationError.y, 0f - clamp, clamp);
		rotationError.z = Mathf.Clamp(rotationError.z, 0f - clamp, clamp);
		return rotationError;
	}

	internal static float FlatDistance(Vector3 from, Vector3 to)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return Vector2.Distance(from.XZ(), to.XZ());
	}

	internal static void IgnoreConnect(Rigidbody rig1, Rigidbody rig2)
	{
		((Joint)((Component)rig1).gameObject.AddComponent<ConfigurableJoint>()).connectedBody = rig2;
	}

	internal static RaycastHit[] SortRaycastResults(RaycastHit[] hitsToSort)
	{
		LinqExtensions.Sort<RaycastHit>((IList<RaycastHit>)hitsToSort, (Comparison<RaycastHit>)RaycastHitComparer);
		return hitsToSort;
	}

	public static Vector3[] GetCircularDirections(int count)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		Vector3[] array = new Vector3[count];
		float num = 360f / (float)count;
		for (int i = 0; i < count; i++)
		{
			float num2 = (float)i * num;
			float num3 = MathF.PI / 180f * num2;
			int num4 = i;
			Vector3 val = new Vector3(Mathf.Cos(num3), 0f, Mathf.Sin(num3));
			array[num4] = val.normalized;
		}
		return array;
	}

	private static int RaycastHitComparer(RaycastHit x, RaycastHit y)
	{
		if (x.distance < y.distance)
		{
			return -1;
		}
		return 1;
	}

	internal static Quaternion GetRandomRotationWithUp(Vector3 normal)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Vector3 onUnitSphere = Random.onUnitSphere;
		onUnitSphere.y = 0f;
		onUnitSphere = Vector3.Cross(normal, Vector3.Cross(normal, onUnitSphere));
		return Quaternion.LookRotation(onUnitSphere, normal);
	}

	public static Bounds GetTotalBounds(GameObject gameObject)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return GetTotalBounds((IEnumerable<Renderer>)(object)gameObject.GetComponentsInChildren<MeshRenderer>());
	}

	internal static Vector3 GetCenterOfMass(Transform transform)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = Vector3.zero;
		float num = 0f;
		for (int i = 0; i < transform.childCount; i++)
		{
			Collider component = ((Component)transform.GetChild(i)).GetComponent<Collider>();
			if (Object.op_Implicit((Object)(object)component))
			{
				val += ((Component)component).transform.position;
				num++;
			}
		}
		val /= num;
		return transform.InverseTransformPoint(val);
	}

	public static Bounds GetTotalBounds(IEnumerable<Renderer> rends)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		Bounds result = default;
		bool flag = true;
		foreach (Renderer rend in rends)
		{
			if (flag)
			{
				result = rend.bounds;
				flag = false;
			}
			else
			{
				result.Encapsulate(rend.bounds);
			}
		}
		return result;
	}

	public static List<Tout> GetComponentListFromComponentArray<Tin, Tout>(IEnumerable<Tin> inComponents) where Tin : Component where Tout : Component
	{
		List<Tout> list = new List<Tout>();
		foreach (Tin inComponent in inComponents)
		{
			Tout component = ((Component)inComponent).GetComponent<Tout>();
			if (Object.op_Implicit((Object)(object)component))
			{
				list.Add(component);
			}
		}
		return list;
	}

	internal static IEnumerable<T> SortBySiblingIndex<T>(IEnumerable<T> componentsToSort) where T : Component
	{
		List<T> list = new List<T>();
		list.AddRange(componentsToSort);
		list.Sort((T p1, T p2) => ((Component)p1).transform.GetSiblingIndex().CompareTo(((Component)p2).transform.GetSiblingIndex()));
		return list;
	}

	internal static float FlatAngle(Vector3 dir1, Vector3 dir2)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return Vector3.Angle(dir1.Flat(), dir2.Flat());
	}

	internal static void SetChildCollidersLayer(Transform root, int layerID)
	{
		Collider[] componentsInChildren = ((Component)root).GetComponentsInChildren<Collider>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			((Component)componentsInChildren[i]).gameObject.layer = layerID;
		}
	}

	internal static void SetJointDrive(ConfigurableJoint joint, float spring, float damper, Rigidbody rig)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		JointDrive angularXDrive = joint.angularXDrive;
		angularXDrive.positionSpring = spring * rig.mass;
		angularXDrive.positionDamper = damper * rig.mass;
		joint.angularXDrive = angularXDrive;
		joint.angularYZDrive = angularXDrive;
	}

	internal static Transform FindChildRecursive(string targetName, Transform root)
	{
		if (((Object)((Component)root).gameObject).name.ToUpper() == targetName.ToUpper())
		{
			return root;
		}
		for (int i = 0; i < root.childCount; i++)
		{
			Transform val = FindChildRecursive(targetName, root.GetChild(i));
			if (!((Object)(object)val == (Object)null) && ((Object)((Component)val).gameObject).name.ToUpper() == targetName.ToUpper())
			{
				return val;
			}
		}
		return null;
	}

	internal static void PhysicsRotateTowards(Rigidbody rig, Vector3 from, Vector3 to, float force)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = Vector3.Cross(from, to);
		Vector3 val2 = val.normalized * Vector3.Angle(from, to);
		rig.AddTorque(val2 * force, (ForceMode)5);
	}

	internal static Vector3 MultiplyVectors(Vector3 v1, Vector3 v2)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		v1.x *= v2.x;
		v1.y *= v2.y;
		v1.z *= v2.z;
		return v1;
	}

	public static Vector3 CubicBezier(Vector3 Start, Vector3 _P1, Vector3 _P2, Vector3 end, float _t)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		return (1f - _t) * QuadraticBezier(Start, _P1, _P2, _t) + _t * QuadraticBezier(_P1, _P2, end, _t);
	}

	public static Vector3 QuadraticBezier(Vector3 start, Vector3 _P1, Vector3 end, float _t)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		return (1f - _t) * LinearBezier(start, _P1, _t) + _t * LinearBezier(_P1, end, _t);
	}

	public static Vector3 LinearBezier(Vector3 start, Vector3 end, float _t)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		return (1f - _t) * start + _t * end;
	}

	internal static Vector3 GetRandomPositionInBounds(Bounds bounds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		return new Vector3(Mathf.Lerp(bounds.min.x, bounds.max.x, Random.value), Mathf.Lerp(bounds.min.y, bounds.max.y, Random.value), Mathf.Lerp(bounds.min.z, bounds.max.z, Random.value));
	}

	internal static GameObject SpawnPrefab(GameObject gameObject, Vector3 position, Quaternion rotation, Transform transform)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = null;
		if (!Application.isEditor)
		{
			val = Object.Instantiate<GameObject>(gameObject);
		}
		if ((Object)(object)val == (Object)null)
		{
			return null;
		}
		val.transform.SetParent(transform);
		val.transform.rotation = rotation;
		val.transform.position = position;
		return val;
	}

	internal static Quaternion GetRotationWithUp(Vector3 forward, Vector3 up)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return Quaternion.LookRotation(Vector3.ProjectOnPlane(forward, up), up);
	}

	internal static float BoxDistance(Vector3 pos1, Vector3 pos2)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		return Mathf.Max(Mathf.Max(Mathf.Max(0f, Mathf.Abs(pos1.x - pos2.x)), Mathf.Abs(pos1.y - pos2.y)), Mathf.Abs(pos1.z - pos2.z));
	}

	internal static bool CanSee(Transform looker, Vector3 pos, float maxAngle = 70f)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (Vector3.Angle(looker.forward, pos - looker.position) > maxAngle)
		{
			return false;
		}
		RaycastHit val = LineCheck(((Component)looker).transform.position, pos, LayerType.TerrainMap, 0f, (QueryTriggerInteraction)1);
		if (Object.op_Implicit((Object)(object)val.transform))
		{
			return false;
		}
		return true;
	}

	internal static bool InBoxRange(Vector3 position1, Vector3 position2, int range)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (Mathf.Abs(position1.x - position2.x) > (float)range)
		{
			return false;
		}
		if (Mathf.Abs(position1.y - position2.y) > (float)range)
		{
			return false;
		}
		if (Mathf.Abs(position1.z - position2.z) > (float)range)
		{
			return false;
		}
		return true;
	}

	internal static State SetRandomSeedFromWorldPos(Vector3 position, int seed)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		position.x = Mathf.RoundToInt(position.x);
		position.y = Mathf.RoundToInt(position.y);
		position.z = Mathf.RoundToInt(position.z);
		State state = Random.state;
		Random.InitState(Mathf.RoundToInt((float)seed + position.x + position.y * 100f + position.z * 10000f));
		return state;
	}

	public static List<Transform> FindAllChildrenWithTag(string targetTag, Transform target)
	{
		List<Transform> list = new List<Transform>();
		for (int i = 0; i < target.childCount; i++)
		{
			Transform child = target.GetChild(i);
			if (((Object)child).name.Contains(targetTag))
			{
				list.Add(child);
			}
			list.AddRange(FindAllChildrenWithTag(targetTag, child));
		}
		return list;
	}

	internal static T[] GridToFlatArray<T>(T[,] grid)
	{
		T[] array = new T[grid.GetLength(0) * grid.GetLength(1)];
		int length = grid.GetLength(0);
		for (int i = 0; i < length; i++)
		{
			for (int j = 0; j < length; j++)
			{
				int num = i * length + j;
				array[num] = grid[j, i];
			}
		}
		return array;
	}

	internal static NativeArray<float> FloatGridToNativeArray(float[,] floats)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		NativeArray<float> result = new NativeArray<float>(floats.GetLength(0) * floats.GetLength(1), (Allocator)3, (NativeArrayOptions)1);
		int length = floats.GetLength(0);
		for (int i = 0; i < length; i++)
		{
			for (int j = 0; j < length; j++)
			{
				int num = i * length + j;
				result[num] = floats[i, j];
			}
		}
		return result;
	}

	internal static float[,] NativeArrayToFloatGrid(NativeArray<float> array, int arrayLength)
	{
		float[,] array2 = new float[arrayLength, arrayLength];
		int length = array.Length;
		for (int i = 0; i < length; i++)
		{
			int num = Mathf.FloorToInt((float)(i / arrayLength));
			int num2 = i - num * arrayLength;
			array2[num, num2] = array[i];
		}
		return array2;
	}

	public static Vector2Int GetIndex_FlatToGrid(int flatIndex, int arrayLength)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		int num = Mathf.FloorToInt((float)(flatIndex / arrayLength));
		int num2 = flatIndex - num * arrayLength;
		return new Vector2Int(num, num2);
	}

	public static int GetIndex_GridToFlat(Vector2Int gridIndex, int arrayLength)
	{
		return gridIndex.x * arrayLength + gridIndex.y;
	}

	internal static List<Vector2Int> GetIndexesInBounds(int xRess, int yRess, Bounds selectionBounds, Bounds totalBounds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		int num = Mathf.RoundToInt(Mathf.InverseLerp(totalBounds.min.x, totalBounds.max.x, selectionBounds.min.x) * (float)xRess);
		int num2 = Mathf.RoundToInt(Mathf.InverseLerp(totalBounds.min.x, totalBounds.max.x, selectionBounds.max.x) * (float)xRess);
		int num3 = Mathf.RoundToInt(Mathf.InverseLerp(totalBounds.min.z, totalBounds.max.z, selectionBounds.min.z) * (float)xRess);
		int num4 = Mathf.RoundToInt(Mathf.InverseLerp(totalBounds.min.z, totalBounds.max.z, selectionBounds.max.z) * (float)yRess);
		List<Vector2Int> list = new List<Vector2Int>();
		for (int i = num; i < num2; i++)
		{
			for (int j = num3; j < num4; j++)
			{
				list.Add(new Vector2Int(i, j));
				IDToWorldPos(i, j, xRess, yRess, totalBounds);
			}
		}
		return list;
	}

	public static Vector3 IDToWorldPos(int x, int y, int xRess, int yRess, Bounds totalBounds)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		float num = (float)x / ((float)xRess - 1f);
		float num2 = (float)y / ((float)yRess - 1f);
		return new Vector3(Mathf.Lerp(totalBounds.min.x, totalBounds.max.x, num), 0f, Mathf.Lerp(totalBounds.min.z, totalBounds.max.z, num2));
	}

	internal static Vector3 GetRadomPointInBounds(Bounds b)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		Vector3 min = b.min;
		Vector3 max = b.max;
		return new Vector3(Mathf.Lerp(min.x, max.x, Random.value), Mathf.Lerp(min.y, max.y, Random.value), Mathf.Lerp(min.z, max.z, Random.value));
	}

	internal static Camera GetMainCamera()
	{
		if ((Object)(object)MainCamera.instance == (Object)null)
		{
			MainCamera.instance = Object.FindAnyObjectByType<MainCamera>();
			MainCamera.instance.cam = ((Component)MainCamera.instance).GetComponent<Camera>();
		}
		return MainCamera.instance.cam;
	}

	internal static Color GetVertexColorAtPoint(Vector3[] verts, Color[] colors, Transform transform, Vector3 point)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (colors.Length == 0)
		{
			return Color.black;
		}
		Color result = Color.black;
		float num = 10000000f;
		for (int i = 0; i < verts.Length; i++)
		{
			Vector3 val = transform.TransformPoint(verts[i]);
			float num2 = Vector3.Distance(point, val);
			if (num2 < num)
			{
				num = num2;
				result = colors[i];
			}
		}
		return result;
	}

	internal static float GetValue(Color color)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		return Mathf.Max(new float[3] { color.r, color.g, color.b });
	}

	public static T RandomSelection<T>(List<T> list)
	{
		if (list == null || list.Count == 0)
		{
			return default;
		}
		return list[Random.Range(0, list.Count)];
	}

	public static bool IsLayerInLayerMask(LayerMask layerMask, int layer)
	{
		return (layerMask.value & (1 << layer)) != 0;
	}

	public static bool IsLayerInLayerMask(LayerType layerType, int layer)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return IsLayerInLayerMask(GetMask(layerType), layer);
	}

	public static Vector3 ZeroY(Vector3 original)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		return new Vector3(original.x, 0f, original.z);
	}

	internal static bool AnyPlayerInZRange(float min, float max)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		foreach (Character allCharacter in Character.AllCharacters)
		{
			if (!allCharacter.isBot && allCharacter.Center.z >= min && allCharacter.Center.z <= max)
			{
				return true;
			}
		}
		return false;
	}

	static HelperFunctions()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
	}
}
