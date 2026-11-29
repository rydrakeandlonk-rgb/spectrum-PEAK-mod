using UnityEngine;

public class DebugRopeSpawner : MonoBehaviour
{
	public GameObject ropeSegment;

	public int segments = 10;

	public float spacing = 0.4f;

	public void Spawn()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		for (int num = ((Component)this).transform.childCount - 1; num >= 0; num--)
		{
			Object.DestroyImmediate((Object)(object)((Component)((Component)this).transform.GetChild(num)).gameObject);
		}
		for (int i = 0; i < segments; i++)
		{
			GameObject val = HelperFunctions.SpawnPrefab(ropeSegment, ((Component)this).transform.position + ((Component)this).transform.up * (0f - spacing) * (float)i, ((Component)this).transform.rotation, ((Component)this).transform);
			if (i > 0)
			{
				((Joint)val.GetComponent<ConfigurableJoint>()).connectedBody = ((Component)((Component)this).transform.GetChild(i - 1)).GetComponent<Rigidbody>();
			}
		}
	}
}
