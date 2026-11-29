using System;
using System.Collections;
using Photon.Pun;
using UnityEngine;

namespace Peak;

public class WarpOnThrow : ItemComponent
{
	public float minVelocity;

	public float minTime;

	public float maxTime;

	public float moveAwayFromWallDistance;

	public ParticleSystem trailFX;

	public SFX_Instance throwSFX;

	private bool _playedSound;

	private bool warped;

	public override void OnEnable()
	{
		((MonoBehaviourPunCallbacks)this).OnEnable();
		GlobalEvents.OnItemThrown = (Action<Item>)Delegate.Combine(GlobalEvents.OnItemThrown, new Action<Item>(OnItemThrown));
	}

	public override void OnDisable()
	{
		((MonoBehaviourPunCallbacks)this).OnDisable();
		GlobalEvents.OnItemThrown = (Action<Item>)Delegate.Remove(GlobalEvents.OnItemThrown, new Action<Item>(OnItemThrown));
		trailFX.Stop(true, (ParticleSystemStopBehavior)1);
	}

	private void OnItemThrown(Item obj)
	{
		if ((Object)(object)obj == (Object)(object)item && Object.op_Implicit((Object)(object)trailFX))
		{
			((MonoBehaviour)this).StartCoroutine(CheckVelocityForTrailRoutiine());
		}
		IEnumerator CheckVelocityForTrailRoutiine()
		{
			float t = 0f;
			while (t < 1f)
			{
				t += Time.deltaTime;
				Vector3 linearVelocity = item.rig.linearVelocity;
				if (linearVelocity.magnitude > minVelocity)
				{
					trailFX.Play();
					if (!_playedSound)
					{
						_playedSound = true;
						throwSFX.Play(((Component)this).transform.position, ((Component)this).transform);
					}
					((Component)trailFX).transform.parent = null;
					while (t < 10f)
					{
						t += Time.deltaTime;
						((Component)trailFX).transform.position = item.Center();
						yield return null;
					}
					t = 1f;
				}
				yield return null;
			}
		}
	}

	public override void OnInstanceDataSet()
	{
	}

	private void OnCollisionEnter(Collision collision)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		if (warped || item.itemState != ItemState.Ground || !((MonoBehaviourPun)this).photonView.IsMine || !Object.op_Implicit((Object)(object)item.lastThrownCharacter))
		{
			return;
		}
		int layer = collision.gameObject.layer;
		if ((LayerMask.op_Implicit(HelperFunctions.terrainMapMask) & (1 << layer)) == 0)
		{
			return;
		}
		Vector3 relativeVelocity = collision.relativeVelocity;
		if (relativeVelocity.magnitude > minVelocity)
		{
			float num = Time.time - item.lastThrownTime;
			if (num > minTime && num < maxTime)
			{
				Vector3 val = collision.contacts[0].point + collision.contacts[0].normal * moveAwayFromWallDistance;
				((MonoBehaviourPun)item.lastThrownCharacter).photonView.RPC("WarpPlayerRPC", (RpcTarget)0, new object[2] { val, true });
				PhotonNetwork.Destroy(((Component)this).gameObject);
				warped = true;
			}
		}
	}
}
