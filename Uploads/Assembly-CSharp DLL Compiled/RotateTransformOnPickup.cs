using UnityEngine;

[RequireComponent(typeof(Item))]
public class RotateTransformOnPickup : MonoBehaviour
{
	public Vector3 rotation;

	public Transform transformToRotate;

	public Item item;

	private void Start()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (item.itemState == ItemState.Held)
		{
			Transform val = transformToRotate;
			val.localEulerAngles += rotation;
		}
	}
}
