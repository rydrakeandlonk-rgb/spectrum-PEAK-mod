using System;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine.UIElements;
using Zorro.Core;
using Zorro.Core.CLI;

public class NetworkStatsPage : DebugPage
{
	private Label m_label;

	private NetworkStats stats;

	private const long OneKb = 1024L;

	private const long OneMb = 1048576L;

	private const long OneGb = 1073741824L;

	private const long OneTb = 1099511627776L;

	public NetworkStatsPage(NetworkStats networkStats)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		stats = networkStats;
		VisualElementStyleSheetSet styleSheets = ((VisualElement)this).styleSheets;
		styleSheets.Add(SingletonAsset<CoreGlobalDependencies>.Instance.DebugPageStyleSheets);
		PhotonNetwork.NetworkStatisticsEnabled = true;
		m_label = new Label();
		((VisualElement)m_label).AddToClassList("info");
		((VisualElement)this).Add((VisualElement)(object)m_label);
	}

	public override void Update()
	{
		((DebugPage)this).Update();
		string text = "bytes in: " + ToPrettySize(stats.m_lastRecievedDelta * 8) + "/s, out: " + ToPrettySize(stats.m_lastSentDelta * 8) + "/s";
		List<(string, ulong)> bytesDeltaSent = stats.GetBytesDeltaSent();
		bytesDeltaSent.Sort(((string, ulong) t1, (string, ulong) t2) => t2.Item2.CompareTo(t1.Item2));
		foreach (var item2 in bytesDeltaSent)
		{
			string item = item2.Item1;
			text = text + Environment.NewLine + item + ": " + ToPrettySize((long)item2.Item2) + "/s";
		}
		((TextElement)m_label).text = text;
	}

	public static string ToPrettySize(long value, int decimalPlaces = 0)
	{
		double num = Math.Round((double)value / 1099511627776.0, decimalPlaces);
		double num2 = Math.Round((double)value / 1073741824.0, decimalPlaces);
		double num3 = Math.Round((double)value / 1048576.0, decimalPlaces);
		double num4 = Math.Round((double)value / 1024.0, decimalPlaces);
		if (!(num > 1.0))
		{
			if (!(num2 > 1.0))
			{
				if (!(num3 > 1.0))
				{
					if (!(num4 > 1.0))
					{
						return $"{Math.Round((double)value, decimalPlaces)}B";
					}
					return $"{num4}Kb";
				}
				return $"{num3}Mb";
			}
			return $"{num2}Gb";
		}
		return $"{num}Tb";
	}
}
