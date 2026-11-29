using System;
using System.Collections.Generic;
using UnityEngine;

namespace Peak;

public static class CLI
{
	public static class Args
	{
		public const string ForceVersion = "forceVersion";

		public const string BuildPath = "buildPath";

		public const string CleanBuild = "cleanBuild";

		public const string GPUCulling = "gpuCulling";

		public const string NumMaps = "numMaps";

		public const string TestBundles = "useAssetBundles";

		public const string ForceBundleRebuild = "rebuildBundles";

		public const string UseExistingMaps = "useExistingMaps";

		public const string BundleSize = "bundleSize";
	}

	private static Dictionary<string, string> _cmdLineArgs;

	private static Dictionary<string, string> ParsedArgs
	{
		get
		{
			if (_cmdLineArgs == null)
			{
				_cmdLineArgs = ParseCommandLineArgs();
			}
			return _cmdLineArgs;
		}
	}

	public static string ForceVersionArg
	{
		get
		{
			if (TryGetArg("forceVersion", out string result))
			{
				return result;
			}
			return string.Empty;
		}
	}

	private static Dictionary<string, string> ParseCommandLineArgs()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		for (int i = 0; i < commandLineArgs.Length; i++)
		{
			string text = commandLineArgs[i];
			if (!text.StartsWith('-'))
			{
				continue;
			}
			string text2 = text;
			text = text2.Substring(1, text2.Length - 1);
			if (i + 1 < commandLineArgs.Length)
			{
				string text3 = commandLineArgs[i + 1];
				if (!text3.StartsWith('-'))
				{
					dictionary[text] = text3;
				}
				else
				{
					dictionary[text] = "";
				}
			}
			else
			{
				dictionary[text] = "";
			}
		}
		return dictionary;
	}

	public static bool TryGetArg(string arg, out string result)
	{
		return ParsedArgs.TryGetValue(arg, out result);
	}

	public static bool TryGetArg(string arg, out bool result)
	{
		result = false;
		if (!TryGetArg(arg, out string result2))
		{
			return false;
		}
		return bool.TryParse(result2, out result);
	}

	public static bool TryGetArg(string arg, out int result)
	{
		result = 0;
		if (!TryGetArg(arg, out string result2))
		{
			return false;
		}
		return int.TryParse(result2, out result);
	}

	public static bool HasArg(string arg)
	{
		bool result = ParsedArgs.TryGetValue(arg, out var value);
		if (value != string.Empty)
		{
			Debug.LogWarning((object)("Arg " + arg + " has a value (" + value + ") which we're ignoring."));
		}
		return result;
	}
}
