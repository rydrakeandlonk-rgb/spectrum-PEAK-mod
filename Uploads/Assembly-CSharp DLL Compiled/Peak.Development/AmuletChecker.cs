using UnityEngine;
using Zorro.Core;

namespace Peak.Development;

[DisallowMultipleComponent]
public class AmuletChecker : MonoBehaviour
{
	private static readonly Vector3 WarpOffset = new Vector3(0f, 3f, -3f);

	private Character _me;

	private Transform _currentAmuletBase;

	private FakeItem _currentAmulet;

	private bool _needsPostSegmentSetup;

	private float _timeLastWarped;

	private void Start()
	{
		if (!((Component)this).TryGetComponent<Character>(ref _me) || (Object)(object)_me != (Object)(object)Character.localCharacter)
		{
			Debug.LogError((object)("You put this script on " + ((Object)this).name + " which is not localCharacter! Disabling self"));
			((Behaviour)this).enabled = false;
		}
		_needsPostSegmentSetup = true;
	}

	private void Update()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (_needsPostSegmentSetup)
		{
			JumpToNextAmulet();
		}
		if (Vector3.Distance(_me.Center, _currentAmuletBase.position) > 50f && Time.time - _timeLastWarped > 3f)
		{
			Debug.LogWarning((object)"Detected too far away from amulet. Warping closer!");
			WarpToCurrentAmulet();
		}
		if (_currentAmulet.pickedUp)
		{
			if ((int)MapHandler.CurrentSegmentNumber < 3)
			{
				MapHandler.JumpToNextSegment();
				_needsPostSegmentSetup = true;
			}
			else
			{
				Debug.LogWarning((object)"Found all amulets! Loading next level");
				LoadNextIsland();
				((Behaviour)this).enabled = false;
			}
		}
	}

	private void LoadNextIsland()
	{
		MapDebugUI.IncrementLevel();
		int nextLevelIndexOrFallback = GameHandler.GetService<NextLevelService>().NextLevelIndexOrFallback;
		string level = SingletonAsset<MapBaker>.Instance.GetLevel(nextLevelIndexOrFallback + NextLevelService.debugLevelIndexOffset);
		Debug.LogWarning((object)("Loading next Island: " + level));
		GameHandler.AddStatus<SceneSwitchingStatus>(new SceneSwitchingStatus());
		RetrievableResourceSingleton<LoadingScreenHandler>.Instance.Load(LoadingScreen.LoadingScreenType.Plane, null, RetrievableResourceSingleton<LoadingScreenHandler>.Instance.LoadSceneProcess(level, networked: true, yieldForCharacterSpawn: true, 0f));
	}

	private void JumpToNextAmulet()
	{
		_needsPostSegmentSetup = false;
		if (TryFindAndSetAmuletSpawner())
		{
			WarpToCurrentAmulet();
		}
	}

	private void WarpToCurrentAmulet()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		_timeLastWarped = Time.time;
		_me.WarpPlayer(_currentAmuletBase.position + WarpOffset, poof: false);
	}

	private bool TryFindAndSetAmuletSpawner()
	{
		PropSpawner_AmuletStatues propSpawner_AmuletStatues = Object.FindFirstObjectByType<PropSpawner_AmuletStatues>();
		if ((Object)(object)propSpawner_AmuletStatues == (Object)null || ((Component)propSpawner_AmuletStatues).transform.childCount == 0)
		{
			Debug.LogError((object)"Couldn't find amulet! AmuletChecker will be broken.");
			return false;
		}
		_currentAmuletBase = ((Component)propSpawner_AmuletStatues).transform.GetChild(0);
		_currentAmulet = ((Component)_currentAmuletBase).gameObject.GetComponentInChildren<FakeItem>();
		return true;
	}

	static AmuletChecker()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
	}
}
