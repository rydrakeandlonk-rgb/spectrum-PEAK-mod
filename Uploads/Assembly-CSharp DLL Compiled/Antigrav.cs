using UnityEngine;

[RequireComponent(typeof(Item))]
public class Antigrav : MonoBehaviour
{
	private Item item;

	public float intensity = 1f;

	private void Start()
	{
		item = ((Component)this).GetComponent<Item>();
		item.antigrav = this;
	}

	private void FixedUpdate()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (item.itemState == ItemState.Ground)
		{
			item.rig.AddForce(-Physics.gravity * intensity, (ForceMode)5);
		}
	}
}
