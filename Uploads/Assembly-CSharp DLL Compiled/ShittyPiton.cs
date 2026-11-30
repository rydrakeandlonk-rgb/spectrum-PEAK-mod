using System;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class ShittyPiton : MonoBehaviourPunCallbacks
{
	private ClimbHandle handle;

	private PhotonView view;

	private float totalSecondsOfHang;

	public GameObject crack;

	public GameObject vfx;

	private float crackScale;

	private int cracksToBreak = 4;

	private float sinceCrack = 10f;

	private bool disabled;

	public SFX_Instance[] cracKSFX;

	public SFX_Instance[] breakSFX;

	private bool isHung;

	private bool isBreaking;

	private void Start()
	{
		view = ((Component)this).GetComponent<PhotonView>();
		handle = ((Component)this).GetComponent<ClimbHandle>();
		ClimbHandle climbHandle = handle;
		climbHandle.onHangStart = (Action<Character>)Delegate.Combine(climbHandle.onHangStart, new Action<Character>(OnHang));
		ClimbHandle climbHandle2 = handle;
		climbHandle2.onHangStop = (Action)Delegate.Combine(climbHandle2.onHangStop, new Action(OnHangStop));
		totalSecondsOfHang = Random.Range(1f, 5f);
	}

	private void OnHangStop()
	{
		isHung = false;
	}

	private void OnHang(Character character)
	{
		isHung = true;
	}

	private void Update()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		if (isBreaking)
		{
			if (isHung)
			{
				sinceCrack += Time.deltaTime;
			}
			if (sinceCrack > 1.5f)
			{
				Crack();
				sinceCrack = 0f;
			}
			crack.transform.localScale = Vector3.Lerp(crack.transform.localScale, Vector3.one * crackScale, Time.deltaTime * 15f);
		}
		else if (view.IsMine && isHung)
		{
			totalSecondsOfHang -= Time.deltaTime;
			if (totalSecondsOfHang < 0f)
			{
				view.RPC("RPCA_StartBreaking", (RpcTarget)0, Array.Empty<object>());
			}
		}
	}

	private void Crack()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		crackScale += 0.75f;
		cracksToBreak--;
		GamefeelHandler.instance.AddPerlinShakeProximity(((Component)this).transform.position, 2f + crackScale);
		for (int i = 0; i < cracKSFX.Length; i++)
		{
			cracKSFX[i].Play(((Component)this).transform.position);
		}
		if (cracksToBreak <= 0 && view.IsMine)
		{
			view.RPC("RPCA_Break", (RpcTarget)0, Array.Empty<object>());
		}
	}

	[PunRPC]
	private void RPCA_Break()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		vfx.transform.SetParent((Transform)null);
		vfx.SetActive(true);
		for (int i = 0; i < breakSFX.Length; i++)
		{
			breakSFX[i].Play(((Component)this).transform.position);
		}
		disabled = true;
		crack.transform.SetParent((Transform)null);
		handle.Break();
	}

	[PunRPC]
	public void RPCA_StartBreaking()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		isBreaking = true;
		crack.SetActive(true);
		Transform transform = crack.transform;
		transform.localScale *= 0f;
	}

	public override void OnPlayerEnteredRoom(Player newPlayer)
	{
		((MonoBehaviourPunCallbacks)this).OnPlayerEnteredRoom(newPlayer);
		if (disabled && !newPlayer.IsLocal && PhotonNetwork.IsMasterClient)
		{
			view.RPC("RPCA_Break", newPlayer, Array.Empty<object>());
		}
	}
}
