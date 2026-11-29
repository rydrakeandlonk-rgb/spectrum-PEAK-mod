using UnityEngine;

public class CampfireSectionGroundStealer : MonoBehaviour
{
	public float offset;

	public GameObject groundParent;

	private void Awake()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		foreach (Transform item in groundParent.transform)
		{
			Transform val = item;
			Bounds bounds = ((Renderer)((Component)val).GetComponent<MeshRenderer>()).bounds;
			if (bounds.center.y > ((Component)this).transform.position.y + offset)
			{
				val.SetParent(((Component)this).transform, true);
			}
		}
	}
}
