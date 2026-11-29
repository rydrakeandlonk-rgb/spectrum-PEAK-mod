using System;

[Serializable]
public class LoginResponse
{
	public bool VersionOkay;

	public int HoursUntilLevel;

	public int MinutesUntilLevel;

	public int SecondsUntilLevel;

	public int LevelIndex;

	public string Message;

	public bool CrossplaySteam;

	public bool CrossplayXbox;

	public bool CrossplayPlayStation;

	public bool CrossplaySwitch;
}
