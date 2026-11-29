using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;
using Zorro.Core;

public class CharacterBalloons : MonoBehaviourPunCallbacks
{
	internal Character character;

	internal List<TiedBalloon> tiedBalloons = new List<TiedBalloon>();

	public GameObject popParticle;

	public Material[] balloonColors;

	public SFX_Instance[] balloonTie;

	public int heldBalloonCount;

	public float balloonSinceGroundedCapAmount = 0.2f;

	public float balloonFloatAmount = 0.1f;

	public float balloonJumpAmount = 0.25f;

	public float lowGravFloatAmount = 0.1f;

	public float lowGravJumpAmount = 0.4f;

	public float headOffset = 0.5f;

	public float extraFloatUpwardMultiplier = 1f;

	private bool _isParachuteOpen;

	public float parachuteYDrag = 0.8f;

	public float parachuteXZDrag = 0.8f;

	public float headUprightForce = 100f;

	public float sinceGroundedParachuteTime = 1.5f;

	private bool lastBalloonCount;

	public int currentBalloonCount => heldBalloonCount + tiedBalloons.Count;

	private void Awake()
	{
		character = ((Component)this).GetComponent<Character>();
	}

	private void FixedUpdate()
	{
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		int num = currentBalloonCount;
		if ((float)character.data.lowGravAmount > 0.01f)
		{
			num -= 2;
			if (num < 0)
			{
				num = 0;
			}
		}
		character.refs.movement.balloonFloatMultiplier = 1f - (balloonFloatAmount * (float)num - lowGravFloatAmount * (float)character.data.lowGravAmount);
		character.refs.movement.balloonJumpMultiplier = 1f + (balloonJumpAmount * (float)num + lowGravJumpAmount * (float)character.data.lowGravAmount);
		if (character.refs.movement.balloonFloatMultiplier < 0f)
		{
			character.refs.movement.balloonFloatMultiplier -= extraFloatUpwardMultiplier;
		}
		Vector3 position = character.Head + Vector3.up * headOffset;
		for (int i = 0; i < tiedBalloons.Count; i++)
		{
			tiedBalloons[i].anchor.position = position;
		}
		if (currentBalloonCount > 0)
		{
			float num2 = Mathf.Clamp(2f - balloonSinceGroundedCapAmount * (float)currentBalloonCount, 0.5f, 2f);
			if (character.data.sinceGrounded > num2)
			{
				character.data.sinceGrounded = num2;
			}
			if (currentBalloonCount >= 6 && !character.data.isGrounded && character.IsLocal)
			{
				Singleton<AchievementManager>.Instance.ThrowAchievement(ACHIEVEMENTTYPE.AeronauticsBadge);
			}
		}
		if (_isParachuteOpen)
		{
			character.data.sinceGrounded = 1f;
			character.refs.movement.ApplyParasolDrag(parachuteYDrag, parachuteXZDrag, ignoreRagdoll: true);
			if (character.data.fallSeconds > 0f)
			{
				character.data.fallSeconds -= Time.fixedDeltaTime;
				character.GetBodypartRig(BodypartType.Torso).AddTorque(Vector3.Cross(((Component)character.GetBodypartRig(BodypartType.Torso)).transform.up, Vector3.up) * headUprightForce, (ForceMode)5);
			}
		}
	}

	public void TieNewBalloon(int colorIndex)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		PhotonNetwork.Instantiate("TiedBalloon", character.Center, Quaternion.identity, (byte)0, (object[])null).GetComponent<TiedBalloon>().Init(this, character.Center.y, colorIndex);
		for (int i = 0; i < balloonTie.Length; i++)
		{
			balloonTie[i].Play(character.Center);
		}
	}

	public void RemoveBalloon(TiedBalloon balloon)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (tiedBalloons.Remove(balloon))
		{
			Object.Instantiate<GameObject>(popParticle, ((Component)balloon.rb).transform.position, Quaternion.identity);
			character.data.sinceGrounded = 0f;
		}
	}

	public void SetParachute(bool shouldOpen)
	{
		if (character.IsLocal && _isParachuteOpen != shouldOpen)
		{
			((MonoBehaviourPun)character).photonView.RPC("RPC_SetParachute", (RpcTarget)0, new object[1] { shouldOpen });
		}
	}

	[PunRPC]
	private void RPC_SetParachute(bool open)
	{
		_isParachuteOpen = open;
		if (open)
		{
			character.refs.parachute.Open();
		}
		else
		{
			character.refs.parachute.Close();
		}
	}
}
