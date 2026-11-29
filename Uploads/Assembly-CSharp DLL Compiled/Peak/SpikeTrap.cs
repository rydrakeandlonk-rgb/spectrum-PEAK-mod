using System;
using System.Collections;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Photon.Pun;
using UnityEngine;

namespace Peak;

public class SpikeTrap : MonoBehaviour
{
	public PhotonView view;

	public Transform spikes;

	public Transform activeSpikeTF;

	public Transform readySpikeTF;

	public Transform restSpikeTF;

	public float spikeWaitTime = 1f;

	public float spikeAttackWaitTime = 1f;

	public float readyTweenTime = 0.3f;

	public float attackTweenTime = 0.2f;

	public float returnToRestTweenTime = 1f;

	public float hitboxActiveTime = 0.1f;

	public GameObject hitbox;

	private bool _isAttacking;

	public SFX_Instance[] attackSFX;

	public SFX_Instance[] restSFX;

	public Collider selfCollider;

	private void Start()
	{
		((Component)spikes).gameObject.SetActive(false);
	}

	private void OnTriggerEnter(Collider other)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (other.enabled && CharacterRagdoll.TryGetCharacterFromCollider(other, out var character) && character.IsLocal && !_isAttacking)
		{
			RaycastHit val = default;
			if (Physics.SphereCast(((Component)this).transform.position + Vector3.up, 0.5f, Vector3.down, ref val, 5f, LayerMask.op_Implicit(HelperFunctions.terrainMapMask)) && (Object)(object)val.collider == (Object)(object)selfCollider)
			{
				view.RPC("SpikeTrapRPC", (RpcTarget)0, Array.Empty<object>());
			}
		}
	}

	[PunRPC]
	private void SpikeTrapRPC()
	{
		_isAttacking = true;
		((MonoBehaviour)this).StartCoroutine(SpikeTrapRoutine());
		IEnumerator SpikeTrapRoutine()
		{
			((Component)spikes).gameObject.SetActive(true);
			TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOMove(spikes, readySpikeTF.position, readyTweenTime, false), (Ease)27);
			yield return (object)new WaitForSeconds(spikeWaitTime);
			if (!hitbox.activeSelf)
			{
				for (int i = 0; i < attackSFX.Length; i++)
				{
					attackSFX[i].Play(((Component)this).transform.position);
				}
			}
			hitbox.SetActive(true);
			TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOMove(spikes, activeSpikeTF.position, attackTweenTime, false), (Ease)27);
			yield return (object)new WaitForSeconds(hitboxActiveTime);
			hitbox.SetActive(false);
			yield return (object)new WaitForSeconds(spikeAttackWaitTime - hitboxActiveTime);
			for (int j = 0; j < restSFX.Length; j++)
			{
				restSFX[j].Play(((Component)this).transform.position);
			}
			TweenSettingsExtensions.OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>(TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOMove(spikes, restSpikeTF.position, returnToRestTweenTime, false), (Ease)4), (TweenCallback)(() =>
			{
				((Component)spikes).gameObject.SetActive(false);
				_isAttacking = false;
			}));
		}
	}
}
