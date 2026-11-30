using Photon.Pun;
using UnityEngine;

[RequireComponent(typeof(PhotonView))]
public class ShelfShroom : MonoBehaviour
{
	private Item item;

	public bool breakOnCollision;

	public float minBreakVelocity;

	public GameObject instantiateOnBreak;

	public Transform instantiatePoint;

	public bool stickToNormal;

	private bool alreadyBroke;

	private void Awake()
	{
		item = ((Component)this).GetComponent<Item>();
	}

	private void OnCollisionEnter(Collision collision)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (((MonoBehaviourPun)item).photonView.IsMine && item.itemState == ItemState.Ground && breakOnCollision && Object.op_Implicit((Object)(object)item.rig))
		{
			Vector3 relativeVelocity = collision.relativeVelocity;
			if (relativeVelocity.magnitude > minBreakVelocity)
			{
				Break(collision);
			}
		}
	}

	public void Break(Collision coll)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (!alreadyBroke)
		{
			alreadyBroke = true;
			string text = "0_Items/" + ((Object)instantiateOnBreak).name;
			Quaternion val = Quaternion.Euler(0f, (float)Random.Range(0, 360), 0f);
			if (stickToNormal)
			{
				val = Quaternion.LookRotation(Vector3.forward, coll.contacts[0].normal);
			}
			PhotonNetwork.Instantiate(text, coll.contacts[0].point, val, (byte)0, (object[])null);
			PhotonNetwork.Destroy(((Component)this).gameObject);
		}
	}
}
