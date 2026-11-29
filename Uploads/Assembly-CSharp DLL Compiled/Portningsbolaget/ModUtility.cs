using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using UnityEngine;

namespace Portningsbolaget;

public static class ModUtility
{
	private const string CHECKSUMS_FILE = "fcs.pb";

	private const StringComparison COMPARISON = StringComparison.OrdinalIgnoreCase;

	private static readonly List<string> INCLUDED_FILES = new List<string>
	{
		"Peak.exe", "UnityEngine.", "Assembly-CSharp.dll", "UnityPlayer.dll", "Managers.dll", "Platforms.dll", "SteamCommon.dll", "GDKCommon.dll", "Utilities.dll", "User.dll",
		"EpicCommon.dll", "PlatformProviders.dll", "Photon.dll", "levels0-31.assetbundle", "levels0-31.assetbundle.manifest", "levels32-63.assetbundle", "levels32-63.assetbundle.manifest", "levels64-95.assetbundle", "levels64-95.assetbundle.manifest", "levels96-127.assetbundle",
		"levels96-127.assetbundle.manifest", "levels128-159.assetbundle", "levels128-159.assetbundle.manifest", "levels160-191.assetbundle", "levels160-191.assetbundle.manifest", "levels192-207.assetbundle", "levels192-207.assetbundle.manifest", "maps.manifest", "level0", "level1",
		"level2", "level3", "level4", "resources.assets", "resources.assets.resS", "resources.resource", "sharedassets0.assets", "sharedassets0.assets.resS", "sharedassets0.resource", "sharedassets1.assets",
		"sharedassets1.assets.resS", "sharedassets1.resource", "sharedassets2.assets", "sharedassets2.assets.resS", "sharedassets2.resource", "sharedassets3.assets", "sharedassets3.assets.resS", "sharedassets3.resource", "sharedassets4.assets", "sharedassets4.assets.resS",
		"sharedassets4.resource", "globalgamemanagers", "globalgamemanagers.assets", "globalgamemanagers.assets.resS", "Zorro.AutoLOD.dll", "Zorro.ControllerSupport.dll", "Zorro.Core.Runtime.dll", "Zorro.JiggleBones.dll", "Zorro.PhotonUtility.dll", "Zorro.Settings.Runtime.dll",
		"Zorro.UI.Runtime.dll"
	};

	public static bool Initialised { get; private set; } = Application.isEditor;

	public static bool UsingMods { get; private set; } = false;

	public static async Task InitialiseAsync()
	{
		if (Application.isEditor)
		{
			Debug.LogError((object)"Initialise Aborted: Running in Editor");
			return;
		}
		try
		{
			Debug.Log((object)"Initialising Mod State...");
			DirectoryInfo parent = Directory.GetParent(Application.dataPath);
			if (parent != null)
			{
				byte[] array = await GetChecksumsAsync(parent.FullName).ConfigureAwait(continueOnCapturedContext: false);
				if (array.Length != 0)
				{
					bool flag = CompareChecksums(LoadChecksums(Application.dataPath), array);
					Debug.Log((object)$"Using Mods: {!flag}");
					UsingMods = !flag;
					Initialised = true;
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
		}
	}

	public static async Task SaveChecksumsAsync(string gameName, string gameFolder)
	{
		_ = 1;
		try
		{
			Debug.Log((object)"Saving Checksums to File...");
			byte[] array = await GetChecksumsAsync(gameFolder).ConfigureAwait(continueOnCapturedContext: false);
			if (array.Length != 0)
			{
				string text = Path.Combine(gameFolder, gameName + "_Data\\");
				if (!Directory.Exists(text))
				{
					Debug.LogError((object)("Invalid Directory: " + text));
					return;
				}
				string filePath = Path.Combine(text, "fcs.pb");
				await File.WriteAllBytesAsync(filePath, array).ConfigureAwait(continueOnCapturedContext: false);
				Debug.Log((object)("Saved Checksums to File: " + filePath));
			}
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
		}
	}

	private static async Task<byte[]> GetChecksumsAsync(string directory)
	{
		Debug.Log((object)"Computing Checksums...");
		if (!Directory.Exists(directory))
		{
			Debug.LogError((object)("Invalid Directory: " + directory));
			return Array.Empty<byte>();
		}
		string[] filePaths = (from path in Directory.EnumerateFiles(directory, "*", SearchOption.AllDirectories)
			select Path.GetRelativePath(directory, path) into text
			where INCLUDED_FILES.Any((string fileName) => text.Contains(fileName))
			select text).OrderBy(Path.GetFileNameWithoutExtension, StringComparer.OrdinalIgnoreCase).ToArray();
		int fileCount = filePaths.Length;
		if (fileCount == 0)
		{
			Debug.LogError((object)("Missing Files: " + directory));
			return Array.Empty<byte>();
		}
		List<Task<byte[]>> list = new List<Task<byte[]>>(fileCount);
		for (int num = 0; num < fileCount; num++)
		{
			string filePath = filePaths[num];
			list.Add(Task.Run(() => ComputeHash(Path.Combine(directory, filePath))));
		}
		byte[][] array = await Task.WhenAll(list);
		if (array.Length != fileCount)
		{
			Debug.LogError((object)"Failed Calculating Checksums");
			return Array.Empty<byte>();
		}
		List<byte> list2 = new List<byte>();
		int num2 = 0;
		for (int num3 = 0; num3 < array.Length; num3++)
		{
			list2.AddRange(array[num3]);
			num2++;
		}
		if (list2.Count == 0)
		{
			Debug.LogError((object)("Failed Getting Checksums: " + directory));
			return Array.Empty<byte>();
		}
		Debug.Log((object)$"Processed Files: {num2}/{filePaths.Length}");
		return list2.ToArray();
	}

	private static byte[] ComputeHash(string filePath)
	{
		try
		{
			using FileStream inputStream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
			using MD5 mD = MD5.Create();
			byte[] array = mD.ComputeHash(inputStream);
			if (array.Length == 0)
			{
				Debug.LogError((object)("Invalid Hash: " + filePath));
				return Array.Empty<byte>();
			}
			return array;
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
			return Array.Empty<byte>();
		}
	}

	private static bool CompareChecksums(byte[] left, byte[] right)
	{
		if (left.Length != right.Length)
		{
			Debug.Log((object)$"Checksums Length Mismatch: {left.Length}/{right.Length}");
			return false;
		}
		for (int i = 0; i < left.Length; i++)
		{
			if (!left[i].Equals(right[i]))
			{
				Debug.Log((object)$"Checksums Index Mismatch: {i} {left[i]} - {right[i]}");
				return false;
			}
		}
		Debug.Log((object)"Checksums Comparison Passed");
		return true;
	}

	private static byte[] LoadChecksums(string directory)
	{
		string text = Path.Combine(directory, "fcs.pb");
		if (!File.Exists(text))
		{
			Debug.LogError((object)("Invalid Filepath: " + text));
			return Array.Empty<byte>();
		}
		try
		{
			byte[] array = File.ReadAllBytes(text);
			if (array.Length == 0)
			{
				Debug.LogError((object)("Invalid Checksums: " + text));
				return Array.Empty<byte>();
			}
			return array;
		}
		catch (Exception ex)
		{
			Debug.LogError((object)ex);
			return Array.Empty<byte>();
		}
	}
}
