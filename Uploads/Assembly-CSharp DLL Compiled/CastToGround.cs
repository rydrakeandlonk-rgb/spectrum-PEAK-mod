using UnityEngine;

public class CastToGround : MonoBehaviour
{
	public bool castOnStart = true;

	public Vector3 offset;

	private void Start()
	{
		if (castOnStart)
		{
			castToGround();
		}
	}

	public void castToGround()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		RaycastHit val = default;
		if (Physics.Raycast(((Component)this).transform.position, Vector3.down, ref val))
		{
			((Component)this).transform.position = val.point + offset;
			((Component)this).transform.rotation = Quaternion.FromToRotation(Vector3.up, val.normal);
		}
	}

	private void Update()
	{
	}
}
