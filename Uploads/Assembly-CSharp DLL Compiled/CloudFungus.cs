using Photon.Pun;
using UnityEngine;

[RequireComponent(typeof(PhotonView))]
public class CloudFungus : MonoBehaviour
{
	private Item item;

	public GameObject instantiateOnBreak;

	public float timeAliveNeeded = 0.5f;

	public float yVelocityNeeded = -1f;

	private float timeAlive;

	private bool alreadyBroke;

	private void Awake()
	{
		item = ((Component)this).GetComponent<Item>();
	}

	private void Update()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (item.itemState != ItemState.Ground || !((MonoBehaviourPun)item).photonView.IsMine)
		{
			((Behaviour)this).enabled = false;
			return;
		}
		if (item.itemState == ItemState.Ground && item.rig.linearVelocity.y < yVelocityNeeded && timeAlive > timeAliveNeeded)
		{
			Break();
		}
		timeAlive += Time.deltaTime;
	}

	public void Break()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (!alreadyBroke)
		{
			alreadyBroke = true;
			string text = "0_Items/" + ((Object)instantiateOnBreak).name;
			Quaternion val = Quaternion.Euler(0f, (float)Random.Range(0, 360), 0f);
			PhotonNetwork.Instantiate(text, ((Component)this).transform.position, val, (byte)0, (object[])null);
			PhotonNetwork.Destroy(((Component)this).gameObject);
		}
	}
}
