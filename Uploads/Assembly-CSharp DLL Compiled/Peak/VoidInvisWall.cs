using System;
using System.Collections;
using Photon.Pun;
using UnityEngine;

namespace Peak;

public class VoidInvisWall : MonoBehaviour, IPunObservable
{
	public GameObject wall;

	public MeshRenderer wallVisual;

	public float fadeSpeed = 0.1f;

	private bool _wallActive = true;

	private bool wallActive
	{
		get
		{
			return _wallActive;
		}
		set
		{
			if (_wallActive != value)
			{
				_wallActive = value;
				wall.gameObject.SetActive(wallActive);
				((MonoBehaviour)this).StartCoroutine(FadeWallRoutine());
			}
		}
	}

	private void OnEnable()
	{
		GlobalEvents.OnSoulFreed = (Action<int>)Delegate.Combine(GlobalEvents.OnSoulFreed, new Action<int>(TestSoul));
	}

	private void OnDisable()
	{
		GlobalEvents.OnSoulFreed = (Action<int>)Delegate.Remove(GlobalEvents.OnSoulFreed, new Action<int>(TestSoul));
	}

	private IEnumerator FadeWallRoutine()
	{
		float normalizedTime = 0f;
		while (normalizedTime < 1f)
		{
			normalizedTime += Time.deltaTime * fadeSpeed;
			((Renderer)wallVisual).material.SetFloat("_Alpha", 1f - normalizedTime);
			yield return null;
		}
	}

	private void TestSoul(int value)
	{
		if (value == 0)
		{
			wallActive = false;
		}
	}

	public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
		if (stream.IsWriting)
		{
			stream.SendNext((object)wallActive);
		}
		else
		{
			wallActive = (bool)stream.ReceiveNext();
		}
	}
}
