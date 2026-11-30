using System;
using Photon.Pun;
using Photon.Realtime;
using Photon.Voice.PUN;
using Photon.Voice.Unity;
using UnityEngine;

public class VoiceClientHandler : MonoBehaviourPunCallbacks
{
	private static VoiceConnection m_VoiceConnection;

	private static Recorder m_LocalRecorder;

	private void Awake()
	{
		PunVoiceClient component = ((Component)this).GetComponent<PunVoiceClient>();
		if ((Object)(object)component == (Object)null)
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
			return;
		}
		if ((Object)(object)PunVoiceClient.Instance != (Object)(object)component)
		{
			Object.Destroy((Object)(object)((Component)this).gameObject);
			return;
		}
		((Component)this).transform.SetParent((Transform)null);
		Object.DontDestroyOnLoad((Object)(object)((Component)this).gameObject);
	}

	private void Start()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		m_VoiceConnection = ((Component)this).GetComponent<VoiceConnection>();
		if ((int)((LoadBalancingClient)m_VoiceConnection.Client).State != 9)
		{
			((LoadBalancingClient)m_VoiceConnection.Client).StateChanged += OnStateChanged;
		}
		else
		{
			InitNetworkVoice();
		}
	}

	private void OnStateChanged(ClientState state, ClientState toState)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		if ((int)toState == 9)
		{
			InitNetworkVoice();
		}
	}

	public override void OnLeftRoom()
	{
		((LoadBalancingClient)m_VoiceConnection.Client).Disconnect();
	}

	public static void InitNetworkVoice()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		if (!((Object)(object)m_LocalRecorder == (Object)null) && !((Object)(object)m_VoiceConnection == (Object)null) && (int)((LoadBalancingClient)m_VoiceConnection.Client).State == 9)
		{
			((LoadBalancingClient)m_VoiceConnection.Client).LoadBalancingPeer.OpChangeGroups(Array.Empty<byte>(), Array.Empty<byte>());
			m_LocalRecorder.InterestGroup = 0;
		}
	}

	public static void LocalPlayerAssigned(Recorder r)
	{
		m_LocalRecorder = r;
		InitNetworkVoice();
	}
}
