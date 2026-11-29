using UnityEngine;

namespace Peak;

public class StatusFieldBox : StatusFieldBase
{
	public Vector3 size;

	private Bounds bounds;

	private void Awake()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		bounds = new Bounds(((Component)this).transform.position, size);
	}

	public override bool CharacterInField(Character c)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		bounds.center = ((Component)this).transform.position;
		return bounds.Contains(c.GetBodypart(BodypartType.Head).transform.position);
	}

	private void OnDrawGizmosSelected()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.red;
		Gizmos.DrawWireCube(((Component)this).transform.position, size);
	}
}
