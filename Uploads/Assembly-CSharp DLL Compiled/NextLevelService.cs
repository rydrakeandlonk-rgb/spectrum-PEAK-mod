using System;
using UnityEngine;
using Zorro.Core;
using Zorro.UI.Modal;

public class NextLevelService : GameService
{
	public struct NextLevelData
	{
		public int CurrentLevelIndex;

		public float StartupTimeWhenQueried;

		public float SecondsLeftFromQueryTime;

		public string DevMessage;

		public int SecondsLeft
		{
			get
			{
				float num = Time.realtimeSinceStartup - StartupTimeWhenQueried;
				float num2 = SecondsLeftFromQueryTime - num;
				if (num2 < 0f && !GameHandler.TryGetStatus<QueryingGameTimeStatus>(out var _))
				{
					CloudAPI.CheckVersion((LoginResponse response) =>
					{
						//IL_0047: Unknown result type (might be due to invalid IL or missing references)
						//IL_0060: Unknown result type (might be due to invalid IL or missing references)
						//IL_0066: Expected Obj, but got Unknown
						//IL_0066: Unknown result type (might be due to invalid IL or missing references)
						//IL_007c: Expected Obj, but got Unknown
						//IL_007c: Expected Obj, but got Unknown
						int levelIndex = SingletonAsset<MapBaker>.Instance.GetLevelIndex(response.LevelIndex);
						GameHandler.GetService<MapBundleService>().LoadBundlesNearestIndex(levelIndex);
						GameHandler.GetService<NextLevelService>().NewData(response);
						if (!response.VersionOkay)
						{
							Modal.OpenModal((HeaderModalOption)new DefaultHeaderModalOption(LocalizedText.GetText("MODAL_OUTOFDATE_TITLE"), LocalizedText.GetText("MODAL_OUTOFDATE_BODY")), (ModalContentOption)new ModalButtonsOption(new Option[1]
							{
								new Option(LocalizedText.GetText("OK"), (Action)null)
							}), (Action)Application.Quit);
						}
					});
				}
				return Mathf.RoundToInt(num2);
			}
		}

		public NextLevelData(LoginResponse login)
		{
			CurrentLevelIndex = login.LevelIndex;
			StartupTimeWhenQueried = Time.realtimeSinceStartup;
			float secondsLeftFromQueryTime = login.HoursUntilLevel * 60 * 60 + login.MinutesUntilLevel * 60 + login.SecondsUntilLevel;
			SecondsLeftFromQueryTime = secondsLeftFromQueryTime;
			DevMessage = login.Message;
		}

		public override string ToString()
		{
			return $"CurrentIndex: {CurrentLevelIndex}, seconds left {SecondsLeft}";
		}
	}

	public static int debugLevelIndexOffset;

	public Optionable<NextLevelData> Data;

	private NextLevelData? _offlineDataFallback;

	private NextLevelData FallbackData
	{
		get
		{
			NextLevelData valueOrDefault = _offlineDataFallback.GetValueOrDefault();
			if (!_offlineDataFallback.HasValue)
			{
				valueOrDefault = CreateFallbackData();
				_offlineDataFallback = valueOrDefault;
			}
			return _offlineDataFallback.Value;
		}
	}

	public int SecondsLeftFallback => FallbackData.SecondsLeft;

	public bool HasReceivedLevelIndex => Data.IsSome;

	public int NextLevelIndexOrFallback
	{
		get
		{
			if (!HasReceivedLevelIndex)
			{
				return OfflineLevelIndex;
			}
			return Data.Value.CurrentLevelIndex;
		}
	}

	public int OfflineLevelIndex => FallbackData.CurrentLevelIndex;

	public void NewData(LoginResponse response)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Data = Optionable<NextLevelData>.Some(new NextLevelData(response));
	}

	private static NextLevelData CreateFallbackData()
	{
		DateTime dateTime = new DateTime(2025, 6, 14, 17, 0, 0);
		int num = (int)Math.Floor((DateTime.UtcNow - dateTime).TotalHours);
		int num2 = 24;
		int num3 = (int)Math.Floor((double)num / (double)num2);
		TimeSpan timeSpan = dateTime.AddHours(num3 * num2).AddHours(num2) - DateTime.UtcNow;
		int hoursUntilLevel = (int)Math.Floor(timeSpan.TotalHours);
		int minutes = timeSpan.Minutes;
		int seconds = timeSpan.Seconds;
		return new NextLevelData(new LoginResponse
		{
			VersionOkay = true,
			HoursUntilLevel = hoursUntilLevel,
			MinutesUntilLevel = minutes,
			SecondsUntilLevel = seconds,
			LevelIndex = num3,
			Message = string.Empty
		});
	}
}
