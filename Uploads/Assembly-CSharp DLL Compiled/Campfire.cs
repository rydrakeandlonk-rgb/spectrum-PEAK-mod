using System;
using System.Collections.Generic;
using Peak;
using Peak.Afflictions;
using Photon.Pun;
using UnityEngine;
using UnityEngine.Serialization;
using Zorro.Core;
using pworld.Scripts.Extensions;

public class Campfire : MonoBehaviour, IInteractibleConstant, IInteractible
{
	public enum FireState
	{
		Off,
		Lit,
		Spent
	}

	private const float k_BuffTick = 2f;

	private static Affliction_NoHunger s_CampfireBuff = new Affliction_NoHunger
	{
		totalTime = 3f
	};

	public Segment advanceToSegment;

	private FireState _state;

	private static List<Campfire> ALL_CAMPFIRES = new List<Campfire>();

	public GameObject enableWhenLit;

	public GameObject disableWhenLit;

	[FormerlySerializedAs("litTime")]
	public float burnsFor = 180f;

	public float cookTime = 5f;

	public Transform logRoot;

	public Vector2 endSize = new Vector2(0.1f, 0.2f);

	public float endRot = 3f;

	[FormerlySerializedAs("litTimeElapsed")]
	public float beenBurningFor;

	public ParticleSystem fireParticles;

	public ParticleSystem smokeParticlesOff;

	public ParticleSystem smokeParticlesLit;

	public float moraleBoostRadius;

	public float moraleBoostBaseline;

	public float moraleBoostPerAdditionalScout;

	public float injuryReduction = 0.2f;

	public SFX_Instance[] fireStart;

	public SFX_Instance[] extinguish;

	public SFX_Instance[] moraleBoost;

	public AudioSource loop;

	public string nameOverride;

	private Item currentlyCookingItem;

	private Renderer mainRenderer;

	private float startRot;

	private bool skipMoraleBoost;

	private Vector2 startSize;

	private bool fireHasStarted;

	private PhotonView view;

	private float _timebuffLastApplied;

	private GloomSafeZone safeZone;

	public bool disableFogFakeMountain;

	public bool forceLit;

	public const float MORALE_BOOST_STAM = 0.25f;

	public const float INJURY_HEAL = -0.2f;

	public const float PETRIFY_HEAL = -0.2f;

	private List<Character> _charactersInRadius = new List<Character>();

	public FireState state
	{
		get
		{
			return _state;
		}
		set
		{
			_state = value;
			UpdateSafeZone();
		}
	}

	public bool CanBurnOut => !EveryoneInRange(moraleBoostRadius);

	public bool Lit
	{
		get
		{
			if (state != FireState.Lit)
			{
				return forceLit;
			}
			return true;
		}
	}

	public float LitProgress => ExtDataTypes.Clamp01(beenBurningFor / burnsFor);

	public bool holdOnFinish => false;

	private void Awake()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		if (forceLit)
		{
			state = FireState.Lit;
		}
		view = ((Component)this).GetComponent<PhotonView>();
		mainRenderer = ((Component)this).GetComponentInChildren<Renderer>();
		safeZone = ((Component)this).GetComponent<GloomSafeZone>();
		EmissionModule emission = fireParticles.emission;
		MinMaxCurve rateOverTime = emission.rateOverTime;
		startRot = rateOverTime.constant;
		MainModule main = fireParticles.main;
		rateOverTime = main.startSize;
		float constantMin = rateOverTime.constantMin;
		main = fireParticles.main;
		rateOverTime = main.startSize;
		startSize = new Vector2(constantMin, rateOverTime.constantMax);
		UpdateLit();
		PlayerHandler.CharacterRegistered = (Action<Character>)Delegate.Combine(PlayerHandler.CharacterRegistered, new Action<Character>(CheckIfSyncNeeded));
	}

	private void OnEnable()
	{
		ALL_CAMPFIRES.Add(this);
	}

	private void OnDisable()
	{
		ALL_CAMPFIRES.Remove(this);
	}

	private void OnDestroy()
	{
		if (((Object)this).name.Contains("Kiln"))
		{
			Debug.Log((object)("CAMPFIRE ALERTO!!! " + ((Object)this).name + " is getting destroyed. I hope this is because of a scene change and not a naughty script blowing me up!!"), (Object)(object)this);
		}
		PlayerHandler.CharacterRegistered = (Action<Character>)Delegate.Remove(PlayerHandler.CharacterRegistered, new Action<Character>(CheckIfSyncNeeded));
	}

	private void Update()
	{
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		if (Lit)
		{
			if (CanBurnOut)
			{
				beenBurningFor += Time.deltaTime;
			}
			ApplyCampfireProtection();
			MainModule main = fireParticles.main;
			MinMaxCurve val = main.startSize;
			val.constantMin = Mathf.Lerp(startSize.x, endSize.x, LitProgress);
			val.constantMax = Mathf.Lerp(startSize.y, endSize.y, LitProgress);
			main.startSize = val;
			EmissionModule emission = fireParticles.emission;
			MinMaxCurve rateOverTime = emission.rateOverTime;
			rateOverTime.constant = Mathf.Lerp(startRot, endRot, LitProgress);
			emission.rateOverTime = rateOverTime;
			if (!fireHasStarted)
			{
				Vector3 position = ((Component)this).transform.position;
				if (!skipMoraleBoost && MoraleBoost.SpawnMoraleBoost(position, moraleBoostRadius, moraleBoostBaseline, moraleBoostPerAdditionalScout))
				{
					for (int i = 0; i < moraleBoost.Length; i++)
					{
						moraleBoost[i].Play(position);
					}
					Singleton<AchievementManager>.Instance.IncrementSteamStat(STEAMSTATTYPE.MoraleBoosts, 1);
				}
				if ((Object)(object)Character.localCharacter != (Object)null && Vector3.Distance(position, Character.localCharacter.Center) <= moraleBoostRadius)
				{
					CharacterAfflictions afflictions = Character.localCharacter.refs.afflictions;
					afflictions.AdjustStatus(CharacterAfflictions.STATUSTYPE.Injury, -0.2f);
					afflictions.AdjustStatus(CharacterAfflictions.STATUSTYPE.Petrify, -0.2f);
				}
				for (int j = 0; j < fireStart.Length; j++)
				{
					fireStart[j].Play(position);
				}
				fireHasStarted = true;
			}
			if (view.IsMine && beenBurningFor > burnsFor)
			{
				view.RPC("Extinguish_Rpc", (RpcTarget)3, Array.Empty<object>());
			}
		}
		else if (fireHasStarted)
		{
			Vector3 position2 = ((Component)this).transform.position;
			for (int k = 0; k < extinguish.Length; k++)
			{
				extinguish[k].Play(position2);
			}
			fireHasStarted = false;
		}
		StupidTextUpdate();
		UpdateAudioLoop();
	}

	private void CheckIfSyncNeeded(Character newCharacter)
	{
		if (view.IsMine && Lit)
		{
			view.RPC("Light_Rpc", ((MonoBehaviourPun)newCharacter).photonView.Owner, new object[2] { false, beenBurningFor });
		}
	}

	private void ApplyCampfireProtection()
	{
		if (Object.op_Implicit((Object)(object)Singleton<OrbFogHandler>.Instance))
		{
			Singleton<OrbFogHandler>.Instance.PlayersAreResting = EveryoneInRange();
		}
		if (!PlayerHandler.Exists || PlayerCharactersInRadius(moraleBoostRadius).Contains(Character.localCharacter))
		{
			CharacterAfflictions afflictions = Character.localCharacter.refs.afflictions;
			if (afflictions.canGetHungry || Time.time - _timebuffLastApplied > 2f)
			{
				afflictions.AddAffliction(s_CampfireBuff);
				_timebuffLastApplied = Time.time;
			}
		}
	}

	private void StupidTextUpdate()
	{
		if (GUIManager.instance.currentInteractable == this)
		{
			GUIManager.instance.RefreshInteractablePrompt();
		}
	}

	private void OnDrawGizmosSelected()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireSphere(((Component)this).transform.position, moraleBoostRadius);
	}

	public Vector3 Center()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		Bounds bounds = mainRenderer.bounds;
		return bounds.center;
	}

	public string GetInteractionText()
	{
		if (!Lit)
		{
			if (!EveryoneInRange(out var printout, moraleBoostRadius))
			{
				return printout;
			}
			return LocalizedText.GetText("LIGHT");
		}
		if (Lit)
		{
			return LocalizedText.GetText("COOK");
		}
		return "";
	}

	public string GetName()
	{
		if (!string.IsNullOrEmpty(nameOverride))
		{
			return LocalizedText.GetText(nameOverride);
		}
		return LocalizedText.GetText("CAMPFIRE");
	}

	public Transform GetTransform()
	{
		return ((Component)this).transform;
	}

	public void HoverEnter()
	{
	}

	public void HoverExit()
	{
	}

	public void Interact(Character interactor)
	{
		if (Lit && (Object)(object)interactor.data.currentItem != (Object)null && interactor.data.currentItem.cooking.canBeCooked)
		{
			currentlyCookingItem = interactor.data.currentItem;
			((Component)interactor.data.currentItem).GetComponent<ItemCooking>().StartCookingVisuals();
		}
	}

	public void Interact_CastFinished(Character interactor)
	{
		if (Lit)
		{
			if (Object.op_Implicit((Object)(object)currentlyCookingItem))
			{
				if (currentlyCookingItem.GetData<IntItemData>(DataEntryKey.CookedAmount).Value == 0)
				{
					Singleton<AchievementManager>.Instance.IncrementSteamStat(STEAMSTATTYPE.MealsCooked, 1);
				}
				((Component)currentlyCookingItem).GetComponent<ItemCooking>().FinishCooking();
			}
		}
		else if (EveryoneInRange(moraleBoostRadius))
		{
			view.RPC("Light_Rpc", (RpcTarget)0, new object[2] { true, 0f });
		}
	}

	public void CancelCast(Character interactor)
	{
		if (Object.op_Implicit((Object)(object)currentlyCookingItem))
		{
			((Component)currentlyCookingItem).GetComponent<ItemCooking>().CancelCookingVisuals();
		}
		currentlyCookingItem = null;
	}

	public void ReleaseInteract(Character interactor)
	{
	}

	public bool IsInteractible(Character interactor)
	{
		if (state == FireState.Off)
		{
			return true;
		}
		if (state == FireState.Spent)
		{
			return false;
		}
		if ((Object)(object)interactor.data.currentItem != (Object)null)
		{
			return interactor.data.currentItem.cooking.canBeCooked;
		}
		return false;
	}

	public List<Character> PlayerCharactersInRadius(float radius)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		_charactersInRadius.Clear();
		Vector3 position = ((Component)this).transform.position;
		foreach (Character allPlayerCharacter in PlayerHandler.GetAllPlayerCharacters())
		{
			if (!allPlayerCharacter.data.dead && !(Vector3.Distance(position, allPlayerCharacter.Center) > radius))
			{
				_charactersInRadius.Add(allPlayerCharacter);
			}
		}
		return _charactersInRadius;
	}

	public bool EveryoneInRange()
	{
		return EveryoneInRange(moraleBoostRadius);
	}

	public bool EveryoneInRange(float range)
	{
		List<Character> list = PlayerCharactersInRadius(range);
		foreach (Character allPlayerCharacter in PlayerHandler.GetAllPlayerCharacters())
		{
			if (!allPlayerCharacter.data.dead && !list.Contains(allPlayerCharacter))
			{
				return false;
			}
		}
		return true;
	}

	public bool EveryoneInRange(out string printout, float range)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		printout = "";
		List<Character> list = PlayerCharactersInRadius(range);
		Vector3 position = ((Component)this).transform.position;
		foreach (Character allPlayerCharacter in PlayerHandler.GetAllPlayerCharacters())
		{
			if (!allPlayerCharacter.data.dead && !list.Contains(allPlayerCharacter))
			{
				float num = Vector3.Distance(position, allPlayerCharacter.Center);
				flag = false;
				printout += $"\n{((MonoBehaviourPun)allPlayerCharacter).photonView.Owner.NickName} {Mathf.RoundToInt(num * CharacterStats.unitsToMeters)}m";
			}
		}
		if (!flag)
		{
			printout = LocalizedText.GetText("CANTLIGHT") + "\n" + printout;
		}
		return flag;
	}

	public bool IsConstantlyInteractable(Character interactor)
	{
		if (state == FireState.Off)
		{
			return true;
		}
		if (state == FireState.Spent)
		{
			return false;
		}
		if ((Object)(object)interactor.data.currentItem != (Object)null)
		{
			return interactor.data.currentItem.cooking.canBeCooked;
		}
		return false;
	}

	public float GetInteractTime(Character interactor)
	{
		return cookTime;
	}

	public void DebugLight()
	{
		view.RPC("Light_Rpc", (RpcTarget)0, new object[2] { true, 0f });
	}

	private void UpdateAudioLoop()
	{
		if (Object.op_Implicit((Object)(object)loop))
		{
			float num = (Lit ? 0.5f : 0f);
			loop.volume = Mathf.Lerp(loop.volume, num, Time.deltaTime * 5f);
		}
	}

	private void HideLogs()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		foreach (Transform item in logRoot)
		{
			((Component)item).gameObject.SetActive(false);
		}
	}

	public void LightWithoutReveal()
	{
		PhotonView val = view;
		if (val != null)
		{
			val.RPC("Light_Rpc", (RpcTarget)3, new object[2] { false, 0f });
		}
	}

	[PunRPC]
	private void Light_Rpc(bool updateSegment, float burningFor)
	{
		state = FireState.Lit;
		beenBurningFor = burningFor;
		Shader.SetGlobalFloat("FakeMountainEnabled", (float)((!disableFogFakeMountain) ? 1 : 0));
		UpdateLit();
		smokeParticlesOff.Stop();
		smokeParticlesLit.Play();
		GUIManager.instance.RefreshInteractablePrompt();
		skipMoraleBoost = !updateSegment;
		if (IsMiniRunEndingCampfire())
		{
			if (PhotonNetwork.IsMasterClient)
			{
				Character.localCharacter.EndGame();
			}
			return;
		}
		if (updateSegment)
		{
			if (Object.op_Implicit((Object)(object)Singleton<MapHandler>.Instance))
			{
				Singleton<MapHandler>.Instance.GoToSegment(advanceToSegment);
			}
			else
			{
				Debug.LogWarning((object)(((Object)this).name + " wants to UpdateSegment when lit but MapHandler doesn't exist."), (Object)(object)this);
			}
		}
		if (updateSegment)
		{
			Quicksave.SaveNow();
			GUIManager.instance.Quicksave();
		}
	}

	private bool IsMiniRunEndingCampfire()
	{
		if (!RunSettings.isMiniRun)
		{
			return false;
		}
		return RunSettings.GetValue(RunSettings.SETTINGTYPE.MiniRunBiome) switch
		{
			0 => advanceToSegment == Segment.Tropics, 
			1 => advanceToSegment == Segment.Alpine, 
			2 => advanceToSegment == Segment.Caldera, 
			_ => false, 
		};
	}

	[PunRPC]
	private void Extinguish_Rpc()
	{
		beenBurningFor = 0f;
		state = FireState.Spent;
		HideLogs();
		UpdateLit();
		smokeParticlesOff.Stop();
		smokeParticlesLit.Stop();
		fireParticles.Stop();
		forceLit = false;
		if (Object.op_Implicit((Object)(object)Singleton<OrbFogHandler>.Instance))
		{
			Singleton<OrbFogHandler>.Instance.PlayersAreResting = false;
		}
	}

	private void UpdateLit()
	{
		if (Object.op_Implicit((Object)(object)enableWhenLit))
		{
			enableWhenLit.SetActive(Lit);
		}
		if (Object.op_Implicit((Object)(object)disableWhenLit))
		{
			disableWhenLit.SetActive(!Lit);
		}
	}

	private void UpdateSafeZone()
	{
		if (Object.op_Implicit((Object)(object)safeZone))
		{
			safeZone.isLit = Lit;
		}
	}

	public static int GetClosestCampfireNextSegment(Vector3 position)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)Singleton<MapHandler>.Instance))
		{
			Campfire campfire = null;
			float num = float.MaxValue;
			foreach (Campfire aLL_CAMPFIRE in ALL_CAMPFIRES)
			{
				float num2 = Vector3.Distance(position, ((Component)aLL_CAMPFIRE).transform.position);
				if (num2 < num)
				{
					campfire = aLL_CAMPFIRE;
					num = num2;
				}
			}
			if ((Object)(object)campfire != (Object)null)
			{
				return (int)campfire.advanceToSegment;
			}
		}
		return 0;
	}

	public static Biome.BiomeType GetClosestCampfireNextBiome(Vector3 position)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)Singleton<MapHandler>.Instance))
		{
			return MapHandler.GetBiomeForSegment(GetClosestCampfireNextSegment(position));
		}
		return Biome.BiomeType.Shore;
	}

	public Campfire()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
	}
}
