using UnityEngine;
using Zorro.Settings;

public class CustomSettingsSaveLoad : ISettingsSaveLoad
{
	public bool TryLoadInt(string key, out int value)
	{
		if (PlayerPrefs.HasKey(key))
		{
			value = PlayerPrefs.GetInt(key);
			return true;
		}
		value = 0;
		return false;
	}

	public void SaveInt(string key, int value)
	{
		PlayerPrefs.SetInt(key, value);
	}

	public bool TryLoadFloat(string key, out float value)
	{
		if (PlayerPrefs.HasKey(key))
		{
			value = PlayerPrefs.GetFloat(key);
			return true;
		}
		value = 0f;
		return false;
	}

	public void SaveFloat(string key, float value)
	{
		PlayerPrefs.SetFloat(key, value);
	}

	public bool TryLoadString(string key, out string value)
	{
		if (PlayerPrefs.HasKey(key))
		{
			value = PlayerPrefs.GetString(key);
			return true;
		}
		value = "";
		return false;
	}

	public void SaveString(string key, string value)
	{
		PlayerPrefs.SetString(key, value);
	}

	public bool TryLoadBool(string key, out bool value)
	{
		if (PlayerPrefs.HasKey(key))
		{
			value = PlayerPrefs.GetInt(key) != 0;
			return true;
		}
		value = false;
		return false;
	}

	public void SaveBool(string key, bool value)
	{
		PlayerPrefs.SetInt(key, value ? 1 : 0);
	}

	public void WriteToDisk()
	{
		PlayerPrefs.Save();
	}
}
