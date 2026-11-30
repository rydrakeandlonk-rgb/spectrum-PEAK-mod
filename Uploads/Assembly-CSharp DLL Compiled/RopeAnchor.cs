using Photon.Pun;
using UnityEngine;

public class RopeAnchor : MonoBehaviour
{
	public GameObject ghostPart;

	public GameObject normalPart;

	public Transform anchorPoint;

	private bool isGhost;

	public PhotonView photonView;

	public bool Ghost
	{
		get
		{
			return isGhost;
		}
		set
		{
			isGhost = value;
			HideAll();
			if (isGhost)
			{
				ghostPart.SetActive(true);
			}
			else
			{
				normalPart.SetActive(true);
			}
		}
	}

	private void Awake()
	{
		photonView = ((Component)this).GetComponent<PhotonView>();
	}

	private void HideAll()
	{
		ghostPart.SetActive(false);
		normalPart.SetActive(false);
	}
}
