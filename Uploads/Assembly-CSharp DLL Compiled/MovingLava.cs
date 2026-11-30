using System;
using Photon.Pun;
using UnityEngine;

public class MovingLava : MonoBehaviour
{
	public float speed = 0.25f;

	public Animator rockAnim;

	private PhotonView view;

	private bool timeToMove;

	private float sinceSync;

	private void Start()
	{
		view = ((Component)this).GetComponent<PhotonView>();
	}

	private void Update()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		if (((Component)this).transform.position.y > 1150f)
		{
			return;
		}
		if (!timeToMove)
		{
			if (PlayersHaveMovedOn())
			{
				view.RPC("RPCA_StartLavaRise", (RpcTarget)0, Array.Empty<object>());
			}
			return;
		}
		Transform transform = ((Component)this).transform;
		transform.position += Vector3.up * speed * Time.deltaTime;
		sinceSync += Time.deltaTime;
		if (sinceSync > 1f)
		{
			sinceSync = 0f;
			view.RPC("RPCA_SyncLavaHeight", (RpcTarget)0, new object[1] { ((Component)this).transform.position.y });
		}
	}

	[PunRPC]
	public void RPCA_SyncLavaHeight(float height)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).transform.position = new Vector3(((Component)this).transform.position.x, height, ((Component)this).transform.position.z);
	}

	[PunRPC]
	public void RPCA_StartLavaRise()
	{
		rockAnim.Play("RockDoor", 0, 0f);
		timeToMove = true;
		GamefeelHandler.instance.AddPerlinShake(3f, 2f, 10f);
		GamefeelHandler.instance.AddPerlinShake(15f, 0.3f);
	}

	private bool PlayersHaveMovedOn()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (Character.AllCharacters.Count == 0)
		{
			return false;
		}
		float num = 879f;
		for (int i = 0; i < Character.AllCharacters.Count; i++)
		{
			if (Character.AllCharacters[i].Center.y > num)
			{
				return true;
			}
		}
		return false;
	}
}
