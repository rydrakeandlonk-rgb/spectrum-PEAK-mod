using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Text;
using Steamworks;
using UnityEngine;
using Zorro.Core;

public class SteamAuthTicketService : GameService
{
	public struct GeneratedTicket
	{
		public string TicketData { get; private set; }

		public HAuthTicket Ticket
		{
			[CompilerGenerated]
			readonly get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return field;
			}
			[CompilerGenerated]
			private set
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				field = value;
			}
		}

		public float TimeCreated { get; private set; }

		public float TimePassed => Time.realtimeSinceStartup - TimeCreated;

		public GeneratedTicket(HAuthTicket ticket, string data)
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			TicketData = data;
			TimeCreated = Time.realtimeSinceStartup;
			Ticket = ticket;
		}
	}

	private Optionable<GeneratedTicket> m_currentTicket;

	private const float TICKET_MAX_LIFETIME = 60f;

	public Optionable<GeneratedTicket> CurrentTicket
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return m_currentTicket;
		}
	}

	public override void Update()
	{
		base.Update();
		VerifyHasValidTicket();
	}

	public void VerifyHasValidTicket()
	{
		if (m_currentTicket.IsNone || (m_currentTicket.IsSome && m_currentTicket.Value.TimePassed > 60f))
		{
			GenerateNewTicket();
		}
	}

	private void GenerateNewTicket()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (m_currentTicket.IsSome)
		{
			CancelSteamTicket(immediate: false);
		}
		(string, HAuthTicket) steamAuthTicket = GetSteamAuthTicket();
		string item = steamAuthTicket.Item1;
		HAuthTicket item2 = steamAuthTicket.Item2;
		GeneratedTicket generatedTicket = new GeneratedTicket(item2, item);
		m_currentTicket = Optionable<GeneratedTicket>.Some(generatedTicket);
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		CancelSteamTicket(immediate: true);
	}

	public void CancelSteamTicket(bool immediate)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		HAuthTicket ticket;
		if (m_currentTicket.IsSome)
		{
			ticket = m_currentTicket.Value.Ticket;
			m_currentTicket = Optionable<GeneratedTicket>.None;
			if (immediate)
			{
				SteamUser.CancelAuthTicket(ticket);
			}
			else
			{
				((MonoBehaviour)GameHandler.Instance).StartCoroutine(CancelOverTime());
			}
		}
		IEnumerator CancelOverTime()
		{
			yield return (object)new WaitForSecondsRealtime(5f);
			SteamUser.CancelAuthTicket(ticket);
		}
	}

	public static (string, HAuthTicket) GetSteamAuthTicket()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		byte[] array = new byte[1024];
		CSteamID steamID = SteamUser.GetSteamID();
		SteamNetworkingIdentity val = default;
		val.SetSteamID(steamID);
		uint num = default;
		HAuthTicket authSessionTicket = SteamUser.GetAuthSessionTicket(array, array.Length, ref num, ref val);
		Array.Resize(ref array, (int)num);
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < num; i++)
		{
			stringBuilder.AppendFormat("{0:x2}", array[i]);
		}
		return (stringBuilder.ToString(), authSessionTicket);
	}
}
