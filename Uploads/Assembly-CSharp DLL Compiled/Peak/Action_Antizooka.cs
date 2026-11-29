using System;
using System.Collections;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Photon.Pun;
using UnityEngine;

namespace Peak;

public class Action_Antizooka : ItemAction
{
	public Vector3 recoilPos;

	public SFX_Instance sfx;

	public float shakeAmount;

	public Transform shell;

	public ParticleSystem muzzleFlash;

	public AudioSource chargeSFX;

	public Vector3 shellInitPos;

	private Tween shellShakeTween;

	protected override void OnEnable()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		base.OnEnable();
		Item item = base.item;
		item.OnPrimaryStarted = (Action)Delegate.Combine(item.OnPrimaryStarted, new Action(PlayChargeFX));
		Item item2 = base.item;
		item2.OnPrimaryCancelled = (Action)Delegate.Combine(item2.OnPrimaryCancelled, new Action(StopChargeFX));
		shellInitPos = ((Component)shell).transform.localPosition;
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		Item item = base.item;
		item.OnPrimaryStarted = (Action)Delegate.Remove(item.OnPrimaryStarted, new Action(PlayChargeFX));
		Item item2 = base.item;
		item2.OnPrimaryCancelled = (Action)Delegate.Remove(item2.OnPrimaryCancelled, new Action(StopChargeFX));
	}

	private void PlayChargeFX()
	{
		shellShakeTween = (Tween)(object)ShortcutExtensions.DOShakePosition(shell, item.usingTimePrimary, 0.1f, 50, 90f, false, false, (ShakeRandomnessMode)0);
		chargeSFX.Play();
	}

	private void StopChargeFX()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (shellShakeTween != null)
		{
			TweenExtensions.Kill(shellShakeTween, false);
		}
		((Component)shell).transform.localPosition = shellInitPos;
		chargeSFX.Stop();
	}

	public override void RunAction()
	{
		if (((MonoBehaviourPun)item).photonView.IsMine)
		{
			((MonoBehaviourPun)item).photonView.RPC("RPCA_Shoot", (RpcTarget)0, Array.Empty<object>());
		}
	}

	[PunRPC]
	private void RPCA_Shoot()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		GamefeelHandler.instance.AddPerlinShakeProximity(((Component)this).transform.position, shakeAmount, 0.3f);
		sfx.Play(item.transform.position);
		shell.localScale = Vector3.zero;
		muzzleFlash.Play();
		((MonoBehaviour)this).StartCoroutine(JuiceRoutine());
		IEnumerator JuiceRoutine()
		{
			item.defaultPos = recoilPos;
			TweenSettingsExtensions.SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>(TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOScale(shell, Vector3.one, 1f), (Ease)27), 0.5f);
			((Component)shell).transform.localPosition = shellInitPos;
			float t = 0f;
			while (t < 1f)
			{
				t += Time.deltaTime * 4f;
				item.defaultPos = Vector3.Lerp(recoilPos, Vector3.zero, t);
				yield return null;
			}
		}
	}
}
