using System;
using Photon.Pun;
using UnityEngine;

namespace Peak;

public class ForceHeroTextTrigger : MonoBehaviourPun
{
	public Vector3 extents;

	public Vector3 centerOffset;

	private Bounds bounds;

	public string textIndex;

	private bool shown;

	public bool mysteryTime;

	public AudioClip clip;

	private void Awake()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		bounds = new Bounds(((Component)this).transform.position + centerOffset, extents);
	}

	private void Update()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (!PhotonNetwork.IsMasterClient)
		{
			return;
		}
		foreach (Character allCharacter in Character.AllCharacters)
		{
			if (bounds.Contains(allCharacter.Center))
			{
				((MonoBehaviourPun)this).photonView.RPC("RPC_PlayHeroTitle", (RpcTarget)0, Array.Empty<object>());
			}
		}
	}

	[PunRPC]
	private void RPC_PlayHeroTitle()
	{
		GUIManager.instance.SetHeroTitle(LocalizedText.GetText(textIndex), clip, mysteryTime);
		((Behaviour)this).enabled = false;
	}

	private void OnDrawGizmosSelected()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.green;
		Gizmos.DrawWireCube(((Component)this).transform.position + centerOffset, extents);
	}
}
