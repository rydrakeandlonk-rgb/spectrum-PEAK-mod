using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;
using pworld.Scripts.Extensions;

public class BreakableRopeAnchor : MonoBehaviour
{
	public float breakAnimTime = 3f;

	public Vector2 breakableTimeMinMax = new Vector2(3f, 8f);

	public float dropSegments = 1f;

	private float willBreakInTime;

	private RopeAnchorWithRope anchor;

	private PhotonView photonView;

	private bool isBreaking;

	private void Awake()
	{
		anchor = ((Component)this).GetComponent<RopeAnchorWithRope>();
		photonView = ((Component)this).GetComponent<PhotonView>();
	}

	private void Start()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		willBreakInTime = ExtDataTypes.PRndRange(breakableTimeMinMax);
	}

	private void Update()
	{
		if (!photonView.IsMine)
		{
			return;
		}
		List<Character> allPlayerCharacters = PlayerHandler.GetAllPlayerCharacters();
		int num = 0;
		foreach (Character item in allPlayerCharacters)
		{
			if (item.data.isRopeClimbing && (Object)(object)item.data.heldRope == (Object)(object)anchor.rope)
			{
				num++;
			}
		}
		if (num > 0)
		{
			willBreakInTime -= Time.deltaTime;
		}
		if (!(willBreakInTime > 0f) && !isBreaking)
		{
			((MonoBehaviour)this).StartCoroutine(Break());
		}
		IEnumerator Break()
		{
			isBreaking = true;
			anchor.rope.Segments += dropSegments;
			float elapsed = 0f;
			float startSegments = anchor.rope.Segments;
			while (elapsed < breakAnimTime)
			{
				elapsed += Time.deltaTime;
				anchor.rope.Segments = Mathf.Lerp(startSegments, startSegments + 1f, elapsed / 0.5f);
				yield return null;
			}
			((MonoBehaviourPun)anchor.rope).photonView.RPC("Detach_Rpc", (RpcTarget)3, new object[1] { anchor.rope.Segments });
		}
	}

	public BreakableRopeAnchor()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}
}
