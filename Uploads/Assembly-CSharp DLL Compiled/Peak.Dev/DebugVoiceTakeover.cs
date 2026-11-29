using System;
using System.Collections;
using Photon.Pun;
using Photon.Voice.Unity;
using UnityEngine;
using UnityEngine.Networking;

namespace Peak.Dev;

public class DebugVoiceTakeover : MonoBehaviour
{
	[SerializeField]
	private bool takeOverOnStart;

	[SerializeField]
	private AudioClip replacementClip;

	[SerializeField]
	private string streamUrl;

	[SerializeField]
	private AudioType audioType = (AudioType)13;

	private void UseAudioClip()
	{
		SetClip(replacementClip);
	}

	private void ActivateStream()
	{
		((MonoBehaviour)this).StartCoroutine(StreamToRecorder());
	}

	private void Start()
	{
		if (((Component)this).GetComponentInParent<PhotonView>().IsMine || !Application.isEditor)
		{
			Object.Destroy((Object)(object)this);
		}
		if (takeOverOnStart)
		{
			UseAudioClip();
		}
	}

	private void SetClip(AudioClip clip)
	{
		((Behaviour)((Component)this).GetComponent<Speaker>()).enabled = false;
		AudioSource component = ((Component)this).GetComponent<AudioSource>();
		component.Stop();
		component.loop = true;
		component.clip = clip;
		component.Play();
	}

	private IEnumerator StreamToRecorder()
	{
		UnityWebRequest request = UnityWebRequest.Get(streamUrl);
		try
		{
			request.downloadHandler = (DownloadHandler)new DownloadHandlerAudioClip(streamUrl, audioType);
			((DownloadHandlerAudioClip)request.downloadHandler).streamAudio = true;
			request.SendWebRequest();
			while (!request.isDone)
			{
				Debug.Log((object)$"Current Progress:{request.downloadProgress}");
				Result result = request.result;
				switch (result - 2)
				{
				case 0:
				case 2:
					Debug.LogWarning((object)("Connection/Data Error: " + request.error));
					yield break;
				case 1:
					Debug.LogWarning((object)("HTTP/Protocol Error: " + request.error));
					yield break;
				}
				if (!(request.downloadProgress < 0.2f))
				{
					AudioClip audioClip = ((DownloadHandlerAudioClip)request.downloadHandler).audioClip;
					if (!Object.op_Implicit((Object)(object)audioClip))
					{
						Debug.LogError((object)"Failed to create audio clip from download");
						yield break;
					}
					SetClip(audioClip);
				}
				yield return null;
			}
		}
		finally
		{
			((IDisposable)request)?.Dispose();
		}
	}

	public DebugVoiceTakeover()
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
	}
}
