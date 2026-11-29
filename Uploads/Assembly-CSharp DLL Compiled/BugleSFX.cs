using System;
using Photon.Pun;
using UnityEngine;

public class BugleSFX : MonoBehaviourPun
{
	private Item item;

	public bool hold;

	private bool t;

	private int currentClip;

	public AudioClip[] bugle;

	public AudioSource buglePlayer;

	public AudioSource bugleEnd;

	public MagicBugle magicBugle;

	public ParticleSystem particle1;

	public ParticleSystem particle2;

	public float currentPitch;

	public float pitchMin = 0.7f;

	public float pitchMax = 1.3f;

	public float volume = 0.35f;

	public float pitchWobble;

	public bool isProp;

	private void Start()
	{
		item = ((Component)this).GetComponent<Item>();
	}

	private void UpdateTooting()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		if (!((MonoBehaviourPun)this).photonView.IsMine)
		{
			return;
		}
		bool flag = item.isUsingPrimary;
		if (Object.op_Implicit((Object)(object)magicBugle) && magicBugle.currentFuel <= 0.02f)
		{
			flag = false;
		}
		if (flag != hold)
		{
			if (flag)
			{
				int num = Random.Range(0, bugle.Length);
				float num2 = Vector3.Dot(item.holderCharacter.data.lookDirection, Vector3.up);
				num2 = (num2 + 1f) / 2f;
				((MonoBehaviourPun)this).photonView.RPC("RPC_StartToot", (RpcTarget)0, new object[2] { num, num2 });
			}
			else
			{
				((MonoBehaviourPun)this).photonView.RPC("RPC_EndToot", (RpcTarget)0, Array.Empty<object>());
			}
			hold = flag;
		}
	}

	[PunRPC]
	private void RPC_StartToot(int clip, float pitch)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		currentPitch = pitch;
		currentClip = clip;
		hold = true;
		if (Object.op_Implicit((Object)(object)particle1) && Object.op_Implicit((Object)(object)particle2))
		{
			if (!particle1.isPlaying)
			{
				particle1.Play();
			}
			if (!particle2.isPlaying)
			{
				particle2.Play();
			}
			EmissionModule emission = particle1.emission;
			EmissionModule emission2 = particle2.emission;
			emission.enabled = true;
			emission2.enabled = true;
		}
	}

	[PunRPC]
	private void RPC_EndToot()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		hold = false;
		if (Object.op_Implicit((Object)(object)particle1) && Object.op_Implicit((Object)(object)particle2))
		{
			EmissionModule emission = particle1.emission;
			EmissionModule emission2 = particle2.emission;
			emission.enabled = false;
			emission2.enabled = false;
		}
	}

	private void Update()
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		UpdateTooting();
		if (hold && !t && !isProp)
		{
			buglePlayer.clip = bugle[currentClip];
			buglePlayer.Play();
			buglePlayer.volume = 0f;
			t = true;
		}
		item.defaultPos = new Vector3(item.defaultPos.x, hold ? 0.5f : 0f, item.defaultPos.z);
		if (hold)
		{
			buglePlayer.volume = Mathf.Lerp(buglePlayer.volume, volume, 10f * Time.deltaTime);
			float num = currentPitch * (1f + Mathf.Sin(Time.time * (1f + pitchWobble)) * pitchWobble);
			num = Mathf.Clamp(num, 0.01f, 0.99f);
			buglePlayer.pitch = Mathf.Lerp(pitchMin, pitchMax, num);
		}
		if (!hold)
		{
			buglePlayer.volume = Mathf.Lerp(buglePlayer.volume, 0f, 10f * Time.deltaTime);
		}
		if (!hold && t)
		{
			t = false;
		}
	}
}
