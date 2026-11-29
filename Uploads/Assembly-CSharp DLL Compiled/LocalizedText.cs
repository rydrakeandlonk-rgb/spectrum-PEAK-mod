using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WebSocketSharp;

[ExecuteAlways]
public class LocalizedText : MonoBehaviour
{
	public enum Language
	{
		English,
		French,
		Italian,
		German,
		SpanishSpain,
		SpanishLatam,
		BRPortuguese,
		Russian,
		Ukrainian,
		SimplifiedChinese,
		TraditionalChinese,
		Japanese,
		Korean,
		Polish,
		Turkish
	}

	public enum FontStyle
	{
		Normal,
		Shadow,
		Fuzzy,
		Outline,
		Custom
	}

	private static Dictionary<string, List<string>> MAIN_TABLE;

	private static Dictionary<string, List<string>> TABLE_PC = new Dictionary<string, List<string>>();

	private static Dictionary<string, List<string>> TABLE_SW = new Dictionary<string, List<string>>();

	private static Dictionary<string, List<string>> TABLE_XB = new Dictionary<string, List<string>>();

	private static Dictionary<string, List<string>> TABLE_PS = new Dictionary<string, List<string>>();

	private static Dictionary<string, List<string>> DIALOGUE_TABLE;

	public static Action OnLangugageChanged;

	public const string MAIN_PATH = "Localization/Localized_Text";

	public const string FULL_PATH = "Assets/Resources/Localization/Localized_Text.csv";

	public const string UNLOCALIZED_PATH = "Localization/Unlocalized_Text";

	public const string FULL_PATH_UNLOCALIZED = "Assets/Resources/Localization/Unlocalized_Text.csv";

	public const string SERIALIZED_TERMS_PATH = "Localization/SerializedTermsData";

	public const string SERIALIZED_DIALOGUE_PATH = "Localization/SerializedDialogueData";

	public const string SERIALIZED_TERMS_PATH_FULL = "Assets/Resources/Localization/SerializedTermsData.txt";

	public const string SERIALIZED_DIALOGUE_PATH_FULL = "Assets/Resources/Localization/SerializedDialogueData.txt";

	public const int LANGUAGE_COUNT = 14;

	public static Language CURRENT_LANGUAGE = Language.English;

	public string index;

	public TMP_Text tmp;

	public bool autoSet = true;

	private int row;

	[SerializeField]
	private string currentText;

	public bool useDebugLanguage;

	public Language debugLanguage;

	public bool tripleIt;

	private const string defaultHeaderName = "Muli";

	private static int lineLength;

	public string addendum;

	public FontStyle fontStyle;

	public const char UNBREAKABLE_SPACE = '\u00a0';

	private static List<char> unbreakableSpaceRequiredChars = new List<char> { '?', '!', ':', ';', '"', '%' };

	public static Dictionary<string, List<string>> mainTable
	{
		get
		{
			if (MAIN_TABLE == null)
			{
				LoadMainTable();
			}
			return MAIN_TABLE;
		}
	}

	public static Dictionary<string, List<string>> platformSpecificTable => TABLE_PC;

	public static Dictionary<string, List<string>> dialogueTable
	{
		get
		{
			if (DIALOGUE_TABLE == null)
			{
				InitDialogueTable();
			}
			return DIALOGUE_TABLE;
		}
	}

	public static bool languageSupportsAllCaps
	{
		get
		{
			if (CURRENT_LANGUAGE == Language.Russian || CURRENT_LANGUAGE == Language.Ukrainian || CURRENT_LANGUAGE == Language.SimplifiedChinese || CURRENT_LANGUAGE == Language.TraditionalChinese || CURRENT_LANGUAGE == Language.Japanese || CURRENT_LANGUAGE == Language.Korean)
			{
				return false;
			}
			return true;
		}
	}

	public static void TryInitTables()
	{
		if (MAIN_TABLE == null)
		{
			LoadMainTable();
		}
		if (DIALOGUE_TABLE == null)
		{
			InitDialogueTable();
		}
	}

	private void OnEnable()
	{
		if (string.IsNullOrEmpty(index))
		{
			index = row.ToString();
		}
		TryFindTextAsset();
		if (Application.isPlaying)
		{
			InitDisplayType();
		}
		RefreshText();
	}

	public void DebugReload()
	{
		LoadMainTable();
		OnEnable();
		RefreshAllText();
	}

	public static void ReloadAll()
	{
		LoadMainTable();
		RefreshAllText();
	}

	private void InitDisplayType()
	{
	}

	[ContextMenu("Debug Serialization")]
	private void DebugSerialization()
	{
		SerializeMainTable();
	}

	private static string SerializeMainTable()
	{
		string text = JsonConvert.SerializeObject((object)mainTable);
		File.WriteAllText("Assets/Resources/Localization/SerializedTermsData.txt", text);
		return text;
	}

	private static string SerializeDialogueTable()
	{
		string text = JsonConvert.SerializeObject((object)dialogueTable);
		File.WriteAllText("Assets/Resources/Localization/SerializedDialogueData.txt", text);
		return text;
	}

	public static void LoadMainTable(bool forceSerialization = true)
	{
		if (Application.isEditor & forceSerialization)
		{
			Object val = Resources.Load("Localization/Localized_Text");
			MAIN_TABLE = CSVReader.SplitCsvDict(((TextAsset)((val is TextAsset) ? val : null)).text);
			Object val2 = Resources.Load("Localization/Unlocalized_Text");
			TextAsset val3 = (TextAsset)(object)((val2 is TextAsset) ? val2 : null);
			MAIN_TABLE = MAIN_TABLE.Concat(CSVReader.SplitCsvDict(val3.text)).ToDictionary((KeyValuePair<string, List<string>> x) => x.Key, (KeyValuePair<string, List<string>> x) => x.Value);
			SerializeMainTable();
		}
		else
		{
			Object val4 = Resources.Load("Localization/SerializedTermsData");
			MAIN_TABLE = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(((TextAsset)((val4 is TextAsset) ? val4 : null)).text);
		}
		if (!Application.isPlaying)
		{
			using Dictionary<string, List<string>>.KeyCollection.Enumerator enumerator = MAIN_TABLE.Keys.GetEnumerator();
			if (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				lineLength = MAIN_TABLE[current].Count;
			}
		}
		InitPlatformSpecificTables();
	}

	public static void InitDialogueTable(bool forceSerialization = false)
	{
	}

	private static void InitPlatformSpecificTables()
	{
		TABLE_PC = new Dictionary<string, List<string>>();
		TABLE_XB = new Dictionary<string, List<string>>();
		TABLE_SW = new Dictionary<string, List<string>>();
		TABLE_PS = new Dictionary<string, List<string>>();
		List<string> list = new List<string>();
		foreach (string key in MAIN_TABLE.Keys)
		{
			if (TryInsertIntoTable(TABLE_PC, key, MAIN_TABLE[key], "_PC") || TryInsertIntoTable(TABLE_XB, key, MAIN_TABLE[key], "_XB") || TryInsertIntoTable(TABLE_SW, key, MAIN_TABLE[key], "_SW") || TryInsertIntoTable(TABLE_PS, key, MAIN_TABLE[key], "_PS"))
			{
				list.Add(key);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			MAIN_TABLE.Remove(list[i]);
		}
	}

	private static bool TryInsertIntoTable(Dictionary<string, List<string>> table, string i, List<string> contents, string refToRemove)
	{
		string text = i;
		if (text.EndsWith(refToRemove))
		{
			text = text.Substring(0, text.LastIndexOf(refToRemove));
			table.Add(text.ToUpperInvariant(), contents);
			return true;
		}
		return false;
	}

	private void TryFindTextAsset()
	{
		tmp = ((Component)this).GetComponent<TMP_Text>();
	}

	public void RefreshText()
	{
		if (useDebugLanguage && !Application.isPlaying)
		{
			CURRENT_LANGUAGE = debugLanguage;
		}
		if (!Object.op_Implicit((Object)(object)tmp))
		{
			TryFindTextAsset();
		}
		if (autoSet)
		{
			currentText = GetText();
			currentText += addendum;
			if (Object.op_Implicit((Object)(object)tmp))
			{
				tmp.text = currentText;
				if (!Application.isPlaying && tripleIt)
				{
					tmp.text = tmp.text + tmp.text + tmp.text;
				}
			}
		}
		UpdateSpriteAsset();
	}

	private void UpdateSpriteAsset()
	{
	}

	private static string FailsafeParsing(string s)
	{
		s = s.Replace("\"\"", "\"");
		_ = CURRENT_LANGUAGE;
		_ = 1;
		return s;
	}

	private static string Frenchify(string s)
	{
		for (int i = 0; i < s.Length; i++)
		{
			if (!unbreakableSpaceRequiredChars.Contains(s[i]))
			{
				continue;
			}
			if (i == 0)
			{
				s = s.Insert(i, '\u00a0'.ToString());
				continue;
			}
			switch (s[i - 1])
			{
			case ' ':
				s = s.Remove(i - 1, 1).Insert(i - 1, '\u00a0'.ToString());
				break;
			default:
				s = s.Insert(i - 1, '\u00a0'.ToString());
				break;
			case '\u00a0':
				break;
			}
		}
		return s;
	}

	private static string ReplaceCustomValues(string s)
	{
		return s;
	}

	public string GetText()
	{
		string text = GetText(index);
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return "";
	}

	public void SetText(string text)
	{
		if (!Object.op_Implicit((Object)(object)tmp))
		{
			TryFindTextAsset();
		}
		if (Object.op_Implicit((Object)(object)tmp))
		{
			tmp.text = text;
		}
		index = "";
	}

	public void SetTextLocalized(string id)
	{
		SetText(GetText(id));
	}

	public void SetIndex(string index)
	{
		if (!this.index.Equals(index))
		{
			this.index = index;
			RefreshText();
		}
	}

	private static string GetText(int intid)
	{
		return GetText(intid.ToString());
	}

	public static string GetText(string id, bool printDebug = true)
	{
		List<string> list = null;
		id = id.ToUpperInvariant();
		try
		{
			List<string> value2;
			if (platformSpecificTable != null && platformSpecificTable.TryGetValue(id, out var value))
			{
				list = value;
			}
			else if (mainTable.TryGetValue(id, out value2))
			{
				list = value2;
			}
			if (list != null)
			{
				string s = list[(int)CURRENT_LANGUAGE];
				s = FailsafeParsing(s);
				if (Ext.IsNullOrEmpty(s))
				{
					s = list[0];
					s = FailsafeParsing(s);
					s = ReplaceCustomValues(s);
				}
				return s;
			}
			if (printDebug)
			{
				return "LOC: " + id;
			}
			Debug.LogError((object)("Failed to load text: " + id));
			return "";
		}
		catch (Exception ex)
		{
			Debug.LogError((object)("Failed to load text: " + id + "\n" + ex));
			return "";
		}
	}

	public static string GetText(string id, Language language)
	{
		try
		{
			return mainTable[id.ToUpperInvariant()][(int)language];
		}
		catch (Exception)
		{
			return "";
		}
	}

	public static string GetText(string id, TextMeshProUGUI text)
	{
		if ((Object)(object)text != (Object)null && (Object)(object)((Component)text).GetComponent<LocalizedText>() == (Object)null)
		{
			((Component)text).gameObject.AddComponent<LocalizedText>().autoSet = false;
		}
		return GetText(id);
	}

	public static string GetText(string id, TextMeshPro text)
	{
		if ((Object)(object)text != (Object)null && (Object)(object)((Component)text).GetComponent<LocalizedText>() == (Object)null)
		{
			((Component)text).gameObject.AddComponent<LocalizedText>().autoSet = false;
		}
		return GetText(id);
	}

	public static string GetText(string id, Text text)
	{
		if ((Object)(object)text != (Object)null && (Object)(object)((Component)text).GetComponent<LocalizedText>() == (Object)null)
		{
			((Component)text).gameObject.AddComponent<LocalizedText>().autoSet = false;
		}
		return GetText(id);
	}

	public static Language GetSystemLanguage()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected I4, but got Unknown
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		SystemLanguage systemLanguage = Application.systemLanguage;
		if ((int)systemLanguage <= 14)
		{
			if ((int)systemLanguage == 10)
			{
				return Language.English;
			}
			if ((int)systemLanguage == 14)
			{
				return Language.French;
			}
		}
		else
		{
			if ((int)systemLanguage == 15)
			{
				return Language.German;
			}
			switch (systemLanguage - 21)
			{
			case 0:
				return Language.Italian;
			case 1:
				return Language.Japanese;
			case 2:
				return Language.Korean;
			case 9:
				return Language.Russian;
			case 19:
				return Language.SimplifiedChinese;
			case 13:
				return GetSpanishLanguage();
			case 17:
				return Language.Ukrainian;
			case 20:
				return Language.TraditionalChinese;
			case 7:
				return Language.BRPortuguese;
			case 6:
				return Language.Polish;
			case 16:
				return Language.Turkish;
			}
		}
		return Language.English;
	}

	private static Language GetSpanishLanguage()
	{
		return Language.SpanishSpain;
	}

	public static void SetLanguageToSystemLanguage()
	{
		CURRENT_LANGUAGE = GetSystemLanguage();
	}

	public static void SetLanguage(int languageInt)
	{
		if (languageInt == -1)
		{
			SetLanguageToSystemLanguage();
		}
		else
		{
			CURRENT_LANGUAGE = (Language)languageInt;
		}
		if (Object.op_Implicit((Object)(object)FontFallbackSwapper.instance))
		{
			if (CURRENT_LANGUAGE == Language.SimplifiedChinese || CURRENT_LANGUAGE == Language.Japanese)
			{
				FontFallbackSwapper.instance.SwitchToSimplified();
			}
			else if (CURRENT_LANGUAGE == Language.TraditionalChinese)
			{
				FontFallbackSwapper.instance.SwitchToTraditional();
			}
		}
		RefreshAllText();
	}

	public static void RefreshAllText()
	{
		LocalizedText[] array = Object.FindObjectsByType<LocalizedText>((FindObjectsInactive)0, (FindObjectsSortMode)0);
		for (int i = 0; i < array.Length; i++)
		{
			array[i].RefreshText();
		}
		OnLangugageChanged?.Invoke();
	}

	public static void AppendCSVLine(string line, string basicPath, string fullPath)
	{
	}

	public static string GetNameIndex(string displayName)
	{
		return "NAME_" + displayName;
	}

	public static string GetDescriptionIndex(string displayName)
	{
		return "DESC_" + displayName;
	}
}
