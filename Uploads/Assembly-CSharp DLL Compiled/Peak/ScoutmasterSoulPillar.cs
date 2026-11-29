using System.Collections;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Photon.Pun;
using UnityEngine;
using UnityEngine.Rendering;

namespace Peak;

public class ScoutmasterSoulPillar : MonoBehaviourPun, IInteractibleConstant, IInteractible, IPunObservable
{
	private bool _broken;

	public GameObject sphereToDisable;

	public Collider colliderToDisable;

	public Animator scoutmasterAnimator;

	public Animator sphereAnimator;

	public ParticleSystem sphereGlow;

	[ColorUsage(false, true)]
	public Color defaultColor;

	[ColorUsage(false, true)]
	public Color glowColor;

	public AudioClip stinger;

	public AudioSource music;

	public float musicFadeTime = 50f;

	public Volume postVolume;

	public AudioSource chargeSFX;

	public ScoutmasterGhostOrbiter scoutGhostOrbiter;

	private int charactersTryingToBreak;

	public Rigidbody[] glassShards;

	public float explosionForce = 1000f;

	public float explosionRadius = 2f;

	public bool holdOnFinish { get; }

	public bool IsInteractible(Character interactor)
	{
		return true;
	}

	public void Interact(Character interactor)
	{
		((MonoBehaviourPun)this).photonView.RPC("RPC_Break", (RpcTarget)0, new object[2] { 1, null });
	}

	public void HoverEnter()
	{
	}

	public void HoverExit()
	{
	}

	public Vector3 Center()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ((Component)this).transform.position;
	}

	public Transform GetTransform()
	{
		return ((Component)this).transform;
	}

	public string GetInteractionText()
	{
		return LocalizedText.GetText("COMMUNE");
	}

	public string GetName()
	{
		return LocalizedText.GetText("NAME_SCOUTMASTERSOUL");
	}

	public bool IsConstantlyInteractable(Character interactor)
	{
		return true;
	}

	public float GetInteractTime(Character interactor)
	{
		return 2f;
	}

	public void Interact_CastFinished(Character interactor)
	{
		((MonoBehaviourPun)this).photonView.RPC("RPC_Break", (RpcTarget)0, new object[2]
		{
			0,
			((MonoBehaviourPun)interactor).photonView
		});
	}

	public void CancelCast(Character interactor)
	{
		((MonoBehaviourPun)this).photonView.RPC("RPC_Break", (RpcTarget)0, new object[2] { 2, null });
	}

	public void ReleaseInteract(Character interactor)
	{
	}

	private void SetBroken(bool value, PhotonView view)
	{
		if (value && !_broken)
		{
			((MonoBehaviour)this).StartCoroutine(BreakTriggeredRoutine(view));
			_broken = true;
		}
	}

	[PunRPC]
	private void RPC_Break(int type, PhotonView view)
	{
		switch (type)
		{
		case 0:
			SetBroken(value: true, view);
			break;
		case 1:
			sphereAnimator.SetBool("Interacting", true);
			chargeSFX.Play();
			sphereGlow.Play();
			charactersTryingToBreak++;
			break;
		case 2:
			charactersTryingToBreak--;
			if (charactersTryingToBreak <= 0)
			{
				sphereAnimator.SetBool("Interacting", false);
				chargeSFX.Stop();
				sphereGlow.Stop();
			}
			break;
		}
	}

	private IEnumerator BreakTriggeredRoutine(PhotonView view)
	{
		scoutmasterAnimator.Play("Free", 0, 0f);
		int i;
		TweenCallback val3 = default;
		for (i = 0; i < glassShards.Length; i++)
		{
			((Component)glassShards[i]).gameObject.SetActive(true);
			glassShards[i].AddExplosionForce(explosionForce, ((Component)this).transform.position, explosionRadius);
			MeshRenderer component = ((Component)glassShards[i]).GetComponent<MeshRenderer>();
			TweenerCore<float, float, FloatOptions> val = TweenSettingsExtensions.SetDelay<TweenerCore<float, float, FloatOptions>>(ShortcutExtensions.DOFloat(((Renderer)component).material, 0f, "_Opacity", 1f), 2f);
			TweenCallback val2 = val3;
			if (val2 == null)
			{
				TweenCallback val4 = () =>
				{
					((Component)glassShards[i]).gameObject.SetActive(false);
				};
				TweenCallback val5 = val4;
				val3 = val4;
				val2 = val5;
			}
			TweenSettingsExtensions.OnComplete<TweenerCore<float, float, FloatOptions>>(val, val2);
			((Renderer)component).material.SetColor("_Tint", glowColor);
			ShortcutExtensions.DOColor(((Renderer)component).material, defaultColor, "_Tint", 2f);
		}
		if (Object.op_Implicit((Object)(object)sphereToDisable))
		{
			sphereToDisable.SetActive(false);
		}
		if (Object.op_Implicit((Object)(object)colliderToDisable))
		{
			colliderToDisable.enabled = false;
		}
		yield return (object)new WaitForSeconds(3f);
		GamefeelHandler.instance.AddPerlinShake(6f, 6f);
		yield return (object)new WaitForSeconds(1f);
		if (PhotonNetwork.IsMasterClient)
		{
			Character component2 = ((Component)view).GetComponent<Character>();
			PhotonNetwork.Instantiate(((Object)scoutGhostOrbiter).name, component2.Center, Quaternion.identity, (byte)0, (object[])null).GetComponent<ScoutmasterGhostOrbiter>().SetOrbitCharacter(component2);
		}
		yield return (object)new WaitForSeconds(2f);
		GlobalEvents.TriggerSoulFreed(0);
		GUIManager.instance.ForcePlayStinger(stinger);
		GlobalEvents.TriggerSoulFreed(1);
		((Component)music).gameObject.SetActive(true);
		float volume = 0f;
		while (volume < 1f)
		{
			volume += Time.deltaTime / musicFadeTime;
			music.volume = volume;
			yield return null;
		}
	}

	public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
		if (stream.IsWriting)
		{
			stream.SendNext((object)_broken);
			return;
		}
		bool value = (bool)stream.ReceiveNext();
		SetBroken(value, null);
	}
}
