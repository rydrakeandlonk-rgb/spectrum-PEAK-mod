using System;
using UnityEngine;
using UnityEngine.Networking;
using Zorro.Core;

public static class CloudAPI
{
	public struct CrossplayConfig(bool steam, bool xbox, bool playStation, bool theSwitch)
	{
		public readonly bool IsValid = true;

		public readonly bool Steam = steam;

		public readonly bool Xbox = xbox;

		public readonly bool PlayStation = playStation;

		public readonly bool Switch = theSwitch;
	}

	public static CrossplayConfig CrossplaySettings { get; private set; }

	public static void OnResponse(LoginResponse response)
	{
		CrossplaySettings = new CrossplayConfig(response.CrossplaySteam, response.CrossplayXbox, response.CrossplayPlayStation, response.CrossplaySwitch);
	}

	public static void CheckVersion(Action<LoginResponse> response)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		response = (Action<LoginResponse>)Delegate.Combine(response, new Action<LoginResponse>(OnResponse));
		GameHandler.AddStatus<QueryingGameTimeStatus>(new QueryingGameTimeStatus());
		BuildVersion val = new BuildVersion(Application.version, "???");
		string text = "https://peaklogin3.azurewebsites.net/api/VersionCheck?version=" + val.ToMatchmaking();
		if (val.BuildName == "beta")
		{
			text = "https://peaklogin-beta.azurewebsites.net/api/VersionCheck?version=" + val.ToMatchmaking();
		}
		Debug.Log((object)("Sending GET Request to: " + text));
		UnityWebRequest request = UnityWebRequest.Get(text);
		((AsyncOperation)request.SendWebRequest()).completed += (AsyncOperation _) =>
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Invalid comparison between Unknown and I4
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Invalid comparison between Unknown and I4
			GameHandler.ClearStatus<QueryingGameTimeStatus>();
			if ((int)request.result == 1)
			{
				string text2 = request.downloadHandler.text;
				LoginResponse obj = JsonUtility.FromJson<LoginResponse>(text2);
				Debug.Log((object)("Got message: " + text2));
				response?.Invoke(obj);
			}
			else
			{
				Debug.Log((object)("Got error: " + request.error));
				if ((int)request.result != 2)
				{
					response?.Invoke(new LoginResponse
					{
						VersionOkay = false
					});
				}
			}
		};
	}

	public static void VerifyLobby(ulong lobbyID, Action<string> response)
	{
		string text = "https://peaklogin.azurewebsites.net/api/VerifyLobby?lobby=" + lobbyID;
		Debug.Log((object)("Sending GET Request to: " + text));
		UnityWebRequest request = UnityWebRequest.Get(text);
		((AsyncOperation)request.SendWebRequest()).completed += (AsyncOperation _) =>
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Invalid comparison between Unknown and I4
			GameHandler.ClearStatus<QueryingGameTimeStatus>();
			if ((int)request.result == 1)
			{
				string text2 = request.downloadHandler.text;
				Debug.Log((object)("Got message: " + text2));
				response?.Invoke(text2);
			}
			else
			{
				Debug.Log((object)("Failed to verify lobby: " + request.error));
			}
		};
	}
}
