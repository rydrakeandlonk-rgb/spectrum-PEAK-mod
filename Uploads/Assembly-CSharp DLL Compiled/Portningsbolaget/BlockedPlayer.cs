using System;
using UnityEngine;

namespace Portningsbolaget;

public struct BlockedPlayer
{
	public string Nickname;

	public int AccountHash;

	public bool OnPlatform;

	public string Serialize()
	{
		return $"{Nickname}_{AccountHash}";
	}

	public bool Deserialize(string data)
	{
		int num = data.LastIndexOf("_", StringComparison.Ordinal);
		if (num == -1)
		{
			Debug.LogError((object)("Failed to deserialize BlockedPlayer no delimiter (_): " + data));
			return false;
		}
		string nickname = data.Substring(0, num);
		int num2 = num + 1;
		string s = data.Substring(num2, data.Length - num2);
		Nickname = nickname;
		if (int.TryParse(s, out var result))
		{
			AccountHash = result;
			return true;
		}
		return false;
	}

	public bool Has(string nickname, int accountHash, bool onPlatform)
	{
		if (accountHash == AccountHash)
		{
			return onPlatform == OnPlatform;
		}
		return false;
	}

	public override string ToString()
	{
		return string.Format("{0}, {1}, {2}", Nickname, AccountHash, OnPlatform ? "This Platform" : "Other Platform");
	}
}
