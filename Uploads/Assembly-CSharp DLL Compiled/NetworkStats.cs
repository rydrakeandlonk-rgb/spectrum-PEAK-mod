using System;
using System.Collections.Generic;
using System.Linq;
using ExitGames.Client.Photon;
using Photon.Pun;
using UnityEngine;
using Zorro.Core;

public class NetworkStats : Singleton<NetworkStats>
{
	public long m_bytesReceivedLastSecond;

	public long m_lastRecievedDelta;

	public long m_bytesSentLastSecond;

	public long m_lastSentDelta;

	private float m_timer;

	private Dictionary<string, ulong> m_binaryStreamsByType = new Dictionary<string, ulong>();

	private Dictionary<string, ulong> m_binaryStreamsByTypeSecond = new Dictionary<string, ulong>();

	private Dictionary<string, ulong> m_binaryStreamsByTypeDelta = new Dictionary<string, ulong>();

	private void Update()
	{
		m_timer += Time.deltaTime;
		if (!(m_timer > 1f))
		{
			return;
		}
		m_timer--;
		m_lastRecievedDelta = ((PhotonPeer)PhotonNetwork.NetworkingClient.LoadBalancingPeer).BytesIn - m_bytesReceivedLastSecond;
		m_bytesReceivedLastSecond = ((PhotonPeer)PhotonNetwork.NetworkingClient.LoadBalancingPeer).BytesIn;
		m_lastSentDelta = ((PhotonPeer)PhotonNetwork.NetworkingClient.LoadBalancingPeer).BytesOut - m_bytesSentLastSecond;
		m_bytesSentLastSecond = ((PhotonPeer)PhotonNetwork.NetworkingClient.LoadBalancingPeer).BytesOut;
		foreach (KeyValuePair<string, ulong> item in m_binaryStreamsByType)
		{
			string key = item.Key;
			ulong value = item.Value;
			UpdateEntry(key, value);
		}
		UpdateEntry("VoiceData", (ulong)PhotonVoiceStats.bytesSent);
		void UpdateEntry(string key2, ulong num2)
		{
			if (m_binaryStreamsByTypeSecond.ContainsKey(key2))
			{
				ulong num = m_binaryStreamsByTypeSecond[key2];
				ulong value2 = num2 - num;
				m_binaryStreamsByTypeDelta[key2] = value2;
			}
			m_binaryStreamsByTypeSecond[key2] = num2;
		}
	}

	public static void RegisterBytesSent<T>(ulong bytesSent)
	{
		Type typeFromHandle = typeof(T);
		if (!Singleton<NetworkStats>.Instance.m_binaryStreamsByType.ContainsKey(typeFromHandle.Name))
		{
			Singleton<NetworkStats>.Instance.m_binaryStreamsByType.Add(typeFromHandle.Name, 0uL);
		}
		Singleton<NetworkStats>.Instance.m_binaryStreamsByType[typeFromHandle.Name] += bytesSent;
	}

	public List<(string, ulong)> GetBytesSent()
	{
		return m_binaryStreamsByType.Select((KeyValuePair<string, ulong> pair) => (Key: pair.Key, Value: pair.Value)).ToList();
	}

	public List<(string, ulong)> GetBytesDeltaSent()
	{
		return m_binaryStreamsByTypeDelta.Select((KeyValuePair<string, ulong> pair) => (Key: pair.Key, Value: pair.Value)).ToList();
	}
}
