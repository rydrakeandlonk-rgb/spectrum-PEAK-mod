using System;
using System.Diagnostics;
using UnityEngine;

namespace Peak.Build;

public static class GitHelper
{
	public static string GetCommitShortHash()
	{
		if (!Application.isEditor)
		{
			return string.Empty;
		}
		try
		{
			return Process.Start(new ProcessStartInfo
			{
				FileName = "git",
				Arguments = "log -1 --pretty=format:\"%h\"",
				UseShellExecute = false,
				RedirectStandardOutput = true
			})?.StandardOutput.ReadToEnd().Trim() ?? string.Empty;
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
			return string.Empty;
		}
	}
}
