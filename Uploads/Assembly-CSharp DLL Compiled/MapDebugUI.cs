using System;
using System.Collections;
using System.Text;
using Peak.Development;
using Peak.Island;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Zorro.Core;
using Zorro.Core.CLI;

[ConsoleClassCustomizer("MapHandler")]
public class MapDebugUI : MonoBehaviour
{
	public const string PrefsKey = "DebugUIEnabled";

	private bool initialized;

	private bool audioInitialized;

	private string scene;

	public TextMeshProUGUI text;

	public TextMeshProUGUI runID;

	[SerializeField]
	private TextMeshProUGUI timer;

	[SerializeField]
	private TextMeshProUGUI cameraPos;

	[SerializeField]
	private TextMeshProUGUI charVel;

	public GameObject canvasToDestroy;

	private static bool s_IsHuntingAmulets;

	private bool _hasInitializedAmuletHunter;

	private bool _foundAmbience;

	private AmbienceAudio _ambience;

	private AudioSource _guiManager;

	private string _versionText;

	private StringBuilder _sb;

	private static bool _enabled;

	public static bool forceInitialization;

	private bool _isOnRun;

	private string position;

	private static bool UiIsVisible
	{
		get
		{
			if (!((Object)(object)GUIManager.instance == (Object)null))
			{
				return ((Behaviour)GUIManager.instance.hudCanvas).isActiveAndEnabled;
			}
			return true;
		}
	}

	public static bool canvasEnabled
	{
		get
		{
			return _enabled;
		}
		set
		{
			Watermark.showDeveloperWatermark = value;
			_enabled = value;
		}
	}

	private static bool CanvasIsVisible
	{
		get
		{
			if (canvasEnabled)
			{
				return UiIsVisible;
			}
			return false;
		}
	}

	private void Start()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (!Application.isEditor && !Debug.isDebugBuild)
		{
			Disable();
			return;
		}
		if (!PlayerPrefs.HasKey("DebugUIEnabled"))
		{
			PlayerPrefs.SetInt("DebugUIEnabled", 0);
			PlayerPrefs.Save();
		}
		canvasEnabled = PlayerPrefs.GetInt("DebugUIEnabled") == 1;
		if (!canvasEnabled)
		{
			Disable();
			return;
		}
		_versionText = ((object)new BuildVersion(Application.version, "???")/*cast due to constrained. prefix*/).ToString();
		Scene activeScene = SceneManager.GetActiveScene();
		scene = activeScene.name;
		((TMP_Text)text).text = _versionText + "\nMap: " + scene;
		_sb = new StringBuilder();
		SceneManager.sceneLoaded += OnSceneLoad;
		((MonoBehaviour)this).StartCoroutine(StartInitialization());
	}

	private void Disable()
	{
		((Behaviour)this).enabled = false;
		canvasToDestroy.GetComponent<StuffFinder>().SelfDestruct();
		Object.Destroy((Object)(object)canvasToDestroy);
	}

	private void OnSceneLoad(Scene _, LoadSceneMode __)
	{
		_ambience = Object.FindFirstObjectByType<AmbienceAudio>();
		GUIManager gUIManager = Object.FindFirstObjectByType<GUIManager>();
		_guiManager = ((gUIManager != null) ? ((Component)gUIManager).GetComponent<AudioSource>() : null);
	}

	[ConsoleCommand]
	public static void IncrementLevel()
	{
		NextLevelService.debugLevelIndexOffset++;
		forceInitialization = true;
	}

	[ConsoleCommand]
	public static void SetMapNumber(int desiredLevelNumber)
	{
		int num = GameHandler.GetService<NextLevelService>().NextLevelIndexOrFallback % SingletonAsset<MapBaker>.Instance.ScenePaths.Length;
		NextLevelService.debugLevelIndexOffset = desiredLevelNumber - num;
	}

	[ConsoleCommand]
	public static void ToggleDebugText()
	{
		int num = ((!canvasEnabled) ? 1 : 0);
		if (canvasEnabled)
		{
			Debug.LogWarning((object)"Disabling debug UI and StuffFinder");
			canvasEnabled = false;
		}
		else
		{
			Debug.LogWarning((object)"Enabling debug UI. You must restart PEAK for this to take effect.");
		}
		PlayerPrefs.SetInt("DebugUIEnabled", num);
		PlayerPrefs.Save();
	}

	[ConsoleCommand]
	public static void StartAmuletCheck()
	{
		s_IsHuntingAmulets = true;
		CharacterSpawner.BlockPassOutSpawns = true;
	}

	private IEnumerator StartInitialization()
	{
		initialized = false;
		forceInitialization = false;
		audioInitialized = true;
		int loopstop = 10;
		while (loopstop-- > 0)
		{
			_ambience = Object.FindFirstObjectByType<AmbienceAudio>();
			MapDebugUI mapDebugUI = this;
			GUIManager gUIManager = Object.FindFirstObjectByType<GUIManager>();
			mapDebugUI._guiManager = ((gUIManager != null) ? ((Component)gUIManager).GetComponent<AudioSource>() : null);
			yield return (object)new WaitForSeconds(0.5f);
		}
		initialized = true;
	}

	private void UpdateRunId()
	{
		if (!_isOnRun && Object.op_Implicit((Object)(object)RunManager.Instance) && CanvasIsVisible)
		{
			((TMP_Text)runID).text = RunManager.Instance.RunId.ToString();
			_isOnRun = true;
		}
		else if (_isOnRun && !Object.op_Implicit((Object)(object)RunManager.Instance))
		{
			((TMP_Text)runID).text = "";
			_isOnRun = false;
		}
	}

	private void Update()
	{
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		if (s_IsHuntingAmulets && !_hasInitializedAmuletHunter && Object.op_Implicit((Object)(object)Character.localCharacter) && MapHandler.ExistsAndInitialized)
		{
			if (!Character.localCharacter.statusesLocked)
			{
				Character.LockStatuses();
			}
			((Component)Character.localCharacter).gameObject.AddComponent<AmuletChecker>();
			_hasInitializedAmuletHunter = true;
		}
		else if (s_IsHuntingAmulets && !GameHandler.IsInGameplayScene)
		{
			Debug.Log((object)"No longer in gameplay scene. Disabling amulet hunt mode!");
			s_IsHuntingAmulets = false;
		}
		if (!canvasEnabled)
		{
			Disable();
			return;
		}
		UpdateRunId();
		if (forceInitialization)
		{
			((MonoBehaviour)this).StartCoroutine(StartInitialization());
		}
		else
		{
			if (!initialized)
			{
				return;
			}
			if (!_foundAmbience && MapHandler.ExistsAndInitialized)
			{
				_ambience = Object.FindFirstObjectByType<AmbienceAudio>();
				_foundAmbience = Object.op_Implicit((Object)(object)_ambience);
			}
			((Behaviour)this.text).enabled = CanvasIsVisible;
			((Behaviour)cameraPos).enabled = CanvasIsVisible;
			((Behaviour)charVel).enabled = CanvasIsVisible && (Object)(object)Character.observedCharacter != (Object)null;
			((Behaviour)timer).enabled = CanvasIsVisible;
			((Behaviour)runID).enabled = CanvasIsVisible;
			if (!CanvasIsVisible)
			{
				return;
			}
			if (_isOnRun)
			{
				Vector3 val = ((Component)MainCamera.instance).transform.position;
				position = val.ToString("0.0");
			}
			else
			{
				position = "";
			}
			_sb.Clear();
			_sb.AppendLine(_versionText + "\nMap: " + scene);
			if (_isOnRun)
			{
				TimeSpan timeSpan = TimeSpan.FromSeconds(RunManager.Instance.TimeSinceRunStarted);
				string text = $"{timeSpan.Minutes}:{timeSpan.Seconds:00}.{timeSpan.Milliseconds:000}";
				((TMP_Text)timer).SetText(text);
			}
			else
			{
				((Behaviour)timer).enabled = false;
			}
			if (((Behaviour)charVel).enabled)
			{
				Vector3 avarageVelocity = Character.observedCharacter.data.avarageVelocity;
				float magnitude = avarageVelocity.magnitude;
				string text2 = ((magnitude > 20f) ? $"<color=red>{magnitude:0.00} u/s</color>" : $"{magnitude:0.00} u/s");
				((TMP_Text)charVel).text = text2;
			}
			((TMP_Text)cameraPos).text = position;
			if (Object.op_Implicit((Object)(object)_ambience) && ((Behaviour)_ambience).isActiveAndEnabled)
			{
				_sb.AppendLine("MainMusic: " + GetAudioString(_ambience.mainMusic));
				_sb.AppendLine("Stinger: " + GetAudioString(_ambience.stingerSource));
				_sb.AppendLine("GUIManager: " + GetAudioString(_guiManager));
			}
			if (MapHandler.ExistsAndInitialized && Singleton<MapHandler>.Instance.GetCurrentBiome() == Biome.BiomeType.Swamp)
			{
				int num = 0;
				int num2 = 0;
				RavenPerch[] allPerches = GloomVoiceConfuser.AllPerches;
				foreach (RavenPerch ravenPerch in allPerches)
				{
					if (ravenPerch.IsOccupied && !ravenPerch.PerchedRaven.IsLeaving)
					{
						num++;
						if (ravenPerch.PerchedRaven.IsAssigned)
						{
							num2++;
						}
					}
				}
				_sb.AppendLine("Ravens: " + OnColor(num2.ToString()) + " " + OffColor("(" + (num - num2) + ")"));
			}
			((TMP_Text)this.text).text = _sb.ToString();
		}
		static string GetAudioString(AudioSource source)
		{
			if (!Object.op_Implicit((Object)(object)source.clip))
			{
				return OffColor("null");
			}
			int num3 = Mathf.RoundToInt(source.volume * 100f);
			if (source.isPlaying && !source.isVirtual && source.volume > 0.1f)
			{
				return OnColor($"{((Object)source.clip).name} [{num3}%]");
			}
			return OffColor($"{((Object)source.clip).name} [{num3}%]");
		}
		static string OffColor(string str)
		{
			return "<color=#d3d3d388>" + str + "</color>";
		}
		static string OnColor(string str)
		{
			return "<color=#ffffff>" + str + "</color>";
		}
	}
}
