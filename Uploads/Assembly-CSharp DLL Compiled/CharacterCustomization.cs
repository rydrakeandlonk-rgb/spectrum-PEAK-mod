using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Photon.Pun;
using Photon.Realtime;
using Unity.Multiplayer.PlayMode;
using UnityEngine;
using UnityEngine.Serialization;
using Zorro.Core;
using Zorro.Core.CLI;

[ConsoleClassCustomizer("Customization")]
public class CharacterCustomization : MonoBehaviour
{
	private Character _character;

	public CustomizationRefs refs;

	public static readonly int MainTex = Shader.PropertyToID("_MainTex");

	private static readonly int SkinColor = Shader.PropertyToID("_SkinColor");

	private static readonly int Spin = Shader.PropertyToID("_Spin");

	private static readonly int VertexGhost = Shader.PropertyToID("_VertexGhost");

	private static readonly int StatusColor = Shader.PropertyToID("_StatusColor");

	private static readonly int StatusGlow = Shader.PropertyToID("_StatusGlow");

	private static readonly int Opacity = Shader.PropertyToID("_Opacity");

	public bool useDebugColor;

	public int debugColorIndex;

	public int maxIdles;

	public Animator PlayerAnimator;

	private PhotonView view;

	public ParticleSystem chickenParticle;

	public Texture passedOutEyes;

	public bool ignorePlayerCosmetics;

	private Texture CurrentEyeTexture;

	[FormerlySerializedAs("diedTexture")]
	public Texture deadEyes;

	public bool forcePresetEyes;

	[FormerlySerializedAs("isDead")]
	public bool isPassedOut;

	public bool isDead;

	[HideInInspector]
	public int currentMedal;

	public Player overridePhotonPlayer;

	public bool isCannibalizable;

	private Tweener chickenTweener;

	private bool _allRenderersHidden;

	private float visualPetrify;

	private bool petrifyStarted;

	public AnimationCurve petrifyCurve;

	private bool petrifyRenderersActive;

	public Color PlayerColor
	{
		get
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			CharacterCustomizationData customizationData = GetCustomizationData(((MonoBehaviourPun)_character).photonView.Owner);
			return Singleton<Customization>.Instance.skins[customizationData.currentSkin].color;
		}
	}

	public Vector3 PlayerColorAsVector
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			Color playerColor = PlayerColor;
			return new Vector3(playerColor.r, playerColor.g, playerColor.b);
		}
	}

	private void Awake()
	{
		view = ((Component)this).GetComponent<PhotonView>();
		_character = ((Component)this).GetComponent<Character>();
	}

	public void Start()
	{
		if (view.IsMine && !_character.isBot)
		{
			SetRandomIdle();
			HideChicken();
			if (((StateMachine<ConnectionState>)GameHandler.GetService<ConnectionService>().StateMachine).CurrentState is InRoomState { hasLoadedCustomization: false } inRoomState)
			{
				inRoomState.hasLoadedCustomization = true;
				((MonoBehaviour)this).StartCoroutine(GetCosmeticsFromSteamRoutine());
				if (_character.IsLocal)
				{
					refs.mainRenderer.updateWhenOffscreen = true;
				}
			}
		}
		Character character = _character;
		character.reviveAction = (Action)Delegate.Combine(character.reviveAction, new Action(OnRevive));
		Character character2 = _character;
		character2.UnPassOutAction = (Action)Delegate.Combine(character2.UnPassOutAction, new Action(OnRevive));
		Player player = ((overridePhotonPlayer != null) ? overridePhotonPlayer : ((MonoBehaviourPun)_character).photonView.Owner);
		PersistentPlayerDataService service = GameHandler.GetService<PersistentPlayerDataService>();
		service.SubscribeToPlayerDataChange(player, OnPlayerDataChange);
		OnPlayerDataChange(service.GetPlayerData(player));
	}

	private IEnumerator GetCosmeticsFromSteamRoutine()
	{
		while (!AchievementManager.GotStats)
		{
			yield return null;
		}
		TryGetCosmeticsFromSteam();
		yield return null;
	}

	private void TryGetCosmeticsFromSteam()
	{
		if (ignorePlayerCosmetics)
		{
			return;
		}
		int value;
		if (CurrentPlayer.Tags.Contains("RandomCosmetics"))
		{
			RandomizeCosmetics();
			SetRandomSkinColor();
		}
		else if (Singleton<AchievementManager>.Instance.GetSteamStatInt(STEAMSTATTYPE.LoadedCosmeticsPreviously, out value))
		{
			if (value > 0)
			{
				if (Singleton<AchievementManager>.Instance.GetSteamStatInt(STEAMSTATTYPE.Cosmetic_Skin, out var value2) && value2 != -1)
				{
					SetCharacterSkinColor(value2);
				}
				else
				{
					SetRandomSkinColor();
				}
				if (Singleton<AchievementManager>.Instance.GetSteamStatInt(STEAMSTATTYPE.Cosmetic_Eyes, out var value3) && value3 != -1)
				{
					SetCharacterEyes(value3);
				}
				else
				{
					SetRandomEyes();
				}
				if (Singleton<AchievementManager>.Instance.GetSteamStatInt(STEAMSTATTYPE.Cosmetic_Mouth, out var value4) && value4 != -1)
				{
					SetCharacterMouth(value4);
				}
				else
				{
					SetRandomMouth();
				}
				if (Singleton<AchievementManager>.Instance.GetSteamStatInt(STEAMSTATTYPE.Cosmetic_Accessory, out var value5) && value4 != -1)
				{
					SetCharacterAccessory(value5);
				}
				else
				{
					SetRandomAccessory();
				}
				if (Singleton<AchievementManager>.Instance.GetSteamStatInt(STEAMSTATTYPE.Cosmetic_Outfit, out var value6) && value6 != -1)
				{
					SetCharacterOutfit(value6);
				}
				else
				{
					SetRandomOutfit();
				}
				if (Singleton<AchievementManager>.Instance.GetSteamStatInt(STEAMSTATTYPE.Cosmetic_Hat, out var value7) && value7 != -1)
				{
					SetCharacterHat(value7);
				}
				else
				{
					SetRandomHat();
				}
				if (Singleton<AchievementManager>.Instance.GetSteamStatInt(STEAMSTATTYPE.Cosmetic_Sash, out var value8) && value8 != -1)
				{
					SetCharacterSash(value8);
				}
				else
				{
					SetCharacterSash(0);
				}
				if (Singleton<AchievementManager>.Instance.GetSteamStatInt(STEAMSTATTYPE.Cosmetic_Medal, out var value9) && value9 != -1)
				{
					SetCharacterMedal(value9);
				}
				else
				{
					SetCharacterMedal(0);
				}
			}
			else
			{
				RandomizeCosmetics();
			}
			Singleton<AchievementManager>.Instance.SetSteamStat(STEAMSTATTYPE.LoadedCosmeticsPreviously, 1);
		}
		else
		{
			SetRandomSkinColor();
		}
	}

	[ConsoleCommand]
	public static void Randomize()
	{
		Character.localCharacter.refs.customization.RandomizeCosmetics();
	}

	public void RandomizeCosmetics()
	{
		SetRandomSkinColor();
		SetRandomEyes();
		SetRandomMouth();
		SetRandomAccessory();
		SetRandomOutfit();
		SetRandomHat();
	}

	private void OnDestroy()
	{
		GameHandler.GetService<PersistentPlayerDataService>()?.UnsubscribeToPlayerDataChange(((MonoBehaviourPun)_character).photonView.Owner, OnPlayerDataChange);
	}

	public void SetCustomizationForRef(CustomizationRefs refs)
	{
		CustomizationRefs customizationRefs = this.refs;
		this.refs = refs;
		PersistentPlayerDataService service = GameHandler.GetService<PersistentPlayerDataService>();
		service.SubscribeToPlayerDataChange(((MonoBehaviourPun)_character).photonView.Owner, OnPlayerDataChange);
		OnPlayerDataChange(service.GetPlayerData(view.Owner));
		this.refs = customizationRefs;
	}

	internal void OnPlayerDataChange(PersistentPlayerData playerData)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0564: Unknown result type (might be due to invalid IL or missing references)
		//IL_0570: Unknown result type (might be due to invalid IL or missing references)
		//IL_0591: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)refs.PlayerRenderers[0] == (Object)null || _character.data.isScoutmaster || ignorePlayerCosmetics)
		{
			return;
		}
		int skinIndex = GetSkinIndex(playerData);
		if (useDebugColor)
		{
			skinIndex = debugColorIndex;
		}
		Renderer[] playerRenderers = refs.PlayerRenderers;
		for (int i = 0; i < playerRenderers.Length; i++)
		{
			playerRenderers[i].material.SetColor(SkinColor, Singleton<Customization>.Instance.skins[skinIndex].color);
		}
		playerRenderers = refs.EyeRenderers;
		for (int i = 0; i < playerRenderers.Length; i++)
		{
			playerRenderers[i].material.SetColor(SkinColor, Singleton<Customization>.Instance.skins[skinIndex].color);
		}
		int fitIndex = GetFitIndex(playerData);
		refs.mainRenderer.sharedMesh = Singleton<Customization>.Instance.fits[fitIndex].fitMesh;
		refs.mainRendererShadow.sharedMesh = Singleton<Customization>.Instance.fits[fitIndex].fitMesh;
		List<Material> list = new List<Material>();
		list.Add(((Renderer)refs.mainRenderer).materials[0]);
		list.Add(Singleton<Customization>.Instance.fits[fitIndex].fitMaterial);
		list.Add(Singleton<Customization>.Instance.fits[fitIndex].fitMaterialShoes);
		((Renderer)refs.mainRenderer).SetSharedMaterials(list);
		if (Singleton<Customization>.Instance.fits[fitIndex].noPants)
		{
			((Component)refs.skirt).gameObject.SetActive(false);
			((Component)refs.shortsShadow).gameObject.SetActive(false);
			((Component)refs.skirtShadow).gameObject.SetActive(false);
			((Component)refs.shorts).gameObject.SetActive(false);
		}
		else if (Singleton<Customization>.Instance.fits[fitIndex].isSkirt)
		{
			((Component)refs.skirt).gameObject.SetActive(true);
			((Component)refs.shortsShadow).gameObject.SetActive(false);
			((Component)refs.skirtShadow).gameObject.SetActive(true);
			((Component)refs.shorts).gameObject.SetActive(false);
			refs.skirt.sharedMaterial = Singleton<Customization>.Instance.fits[fitIndex].fitPantsMaterial;
		}
		else
		{
			((Component)refs.skirt).gameObject.SetActive(false);
			((Component)refs.shortsShadow).gameObject.SetActive(true);
			((Component)refs.skirtShadow).gameObject.SetActive(false);
			((Component)refs.shorts).gameObject.SetActive(true);
			refs.shorts.sharedMaterial = Singleton<Customization>.Instance.fits[fitIndex].fitPantsMaterial;
		}
		refs.playerHats[0].material = Singleton<Customization>.Instance.fits[fitIndex].fitHatMaterial;
		refs.playerHats[1].material = Singleton<Customization>.Instance.fits[fitIndex].fitHatMaterial;
		int eyesIndex = GetEyesIndex(playerData);
		CurrentEyeTexture = Singleton<Customization>.Instance.eyes[eyesIndex].texture;
		playerRenderers = refs.EyeRenderers;
		for (int i = 0; i < playerRenderers.Length; i++)
		{
			playerRenderers[i].material.SetTexture(MainTex, CurrentEyeTexture);
		}
		int mouthIndex = GetMouthIndex(playerData);
		refs.mouthRenderer.material.SetTexture(MainTex, Singleton<Customization>.Instance.mouths[mouthIndex].texture);
		int accessoryIndex = GetAccessoryIndex(playerData);
		refs.accessoryRenderer.material.SetTexture(MainTex, Singleton<Customization>.Instance.accessories[accessoryIndex].texture);
		refs.accessoryRenderer.material.renderQueue = (Singleton<Customization>.Instance.accessories[accessoryIndex].drawUnderEye ? 3007 : 3009);
		refs.accessoryEnabled = !Singleton<Customization>.Instance.accessories[accessoryIndex].isThirdEye && !_allRenderersHidden && !_character.data.isSkeleton;
		refs.thirdEye.gameObject.SetActive(Singleton<Customization>.Instance.accessories[accessoryIndex].isThirdEye);
		int num = playerData.customizationData.currentHat;
		if (Singleton<Customization>.Instance.fits[fitIndex].overrideHat)
		{
			num = Singleton<Customization>.Instance.fits[fitIndex].overrideHatIndex;
		}
		MeshFilter val = null;
		for (int j = 0; j < refs.playerHats.Length; j++)
		{
			((Component)refs.playerHats[j]).gameObject.SetActive(num == j);
			if (num == j)
			{
				val = ((Component)refs.playerHats[j]).GetComponent<MeshFilter>();
			}
		}
		if (!Object.op_Implicit((Object)(object)val))
		{
			val = ((Component)refs.playerHats[0]).GetComponent<MeshFilter>();
		}
		refs.hatShadowMeshFilter.sharedMesh = val.sharedMesh;
		((Component)refs.hatShadowMeshFilter).transform.SetPositionAndRotation(((Component)val).transform.position, ((Component)val).transform.rotation);
		((Component)refs.hatShadowMeshFilter).transform.localScale = ((Component)val).transform.localScale;
		List<Material> list2 = new List<Material>();
		list2.Add(refs.sashRenderer.materials[0]);
		int sashIndex = GetSashIndex(playerData);
		list2.Add(refs.sashAscentMaterials[sashIndex]);
		refs.sashRenderer.SetMaterials(list2);
		int medalIndex = GetMedalIndex(playerData);
		((Component)refs.medalRenderer).gameObject.SetActive(medalIndex == 1);
		currentMedal = medalIndex;
		if (Object.op_Implicit((Object)(object)_character) && Object.op_Implicit((Object)(object)_character.refs.hideTheBody))
		{
			_character.refs.hideTheBody.Refresh();
		}
	}

	public static int GetEyesIndex(PersistentPlayerData playerData)
	{
		int num = playerData.customizationData.currentEyes;
		if (num >= Singleton<Customization>.Instance.eyes.Length)
		{
			num = 0;
		}
		return num;
	}

	public static int GetSkinIndex(PersistentPlayerData playerData)
	{
		int num = playerData.customizationData.currentSkin;
		if (num >= Singleton<Customization>.Instance.skins.Length)
		{
			num = 0;
		}
		return num;
	}

	public static int GetFitIndex(PersistentPlayerData playerData)
	{
		int num = playerData.customizationData.currentOutfit;
		if (num >= Singleton<Customization>.Instance.fits.Length)
		{
			num = 0;
		}
		return num;
	}

	public static int GetMouthIndex(PersistentPlayerData playerData)
	{
		int num = playerData.customizationData.currentMouth;
		if (num >= Singleton<Customization>.Instance.mouths.Length)
		{
			num = 0;
		}
		return num;
	}

	public static int GetAccessoryIndex(PersistentPlayerData playerData)
	{
		int num = playerData.customizationData.currentAccessory;
		if (num >= Singleton<Customization>.Instance.accessories.Length)
		{
			num = 0;
		}
		return num;
	}

	public static int GetSashIndex(PersistentPlayerData playerData)
	{
		int num = playerData.customizationData.currentSash;
		if (num >= Singleton<Customization>.Instance.sashes.Length)
		{
			num = Singleton<Customization>.Instance.sashes.Length - 1;
		}
		return num;
	}

	public static int GetMedalIndex(PersistentPlayerData playerData)
	{
		int num = playerData.customizationData.currentMedal;
		if (num >= Singleton<Customization>.Instance.medals.Length)
		{
			num = Singleton<Customization>.Instance.medals.Length - 1;
		}
		return num;
	}

	public static void SetCharacterSkinColor(int index)
	{
		if (index >= Singleton<Customization>.Instance.skins.Length)
		{
			index = 0;
		}
		CharacterCustomizationData customizationData = GetCustomizationData(PhotonNetwork.LocalPlayer);
		customizationData.currentSkin = index;
		SetCustomizationData(customizationData, PhotonNetwork.LocalPlayer);
		Singleton<AchievementManager>.Instance.SetSteamStat(STEAMSTATTYPE.Cosmetic_Skin, index);
	}

	public static void SetCharacterEyes(int index)
	{
		if (index >= Singleton<Customization>.Instance.eyes.Length)
		{
			index = 0;
		}
		CharacterCustomizationData customizationData = GetCustomizationData(PhotonNetwork.LocalPlayer);
		customizationData.currentEyes = index;
		SetCustomizationData(customizationData, PhotonNetwork.LocalPlayer);
		Singleton<AchievementManager>.Instance.SetSteamStat(STEAMSTATTYPE.Cosmetic_Eyes, index);
	}

	public static void SetCharacterMouth(int index)
	{
		if (index >= Singleton<Customization>.Instance.mouths.Length)
		{
			index = 0;
		}
		CharacterCustomizationData customizationData = GetCustomizationData(PhotonNetwork.LocalPlayer);
		customizationData.currentMouth = index;
		SetCustomizationData(customizationData, PhotonNetwork.LocalPlayer);
		Singleton<AchievementManager>.Instance.SetSteamStat(STEAMSTATTYPE.Cosmetic_Mouth, index);
	}

	public static void SetCharacterAccessory(int index)
	{
		if (index >= Singleton<Customization>.Instance.accessories.Length)
		{
			index = 0;
		}
		CharacterCustomizationData customizationData = GetCustomizationData(PhotonNetwork.LocalPlayer);
		customizationData.currentAccessory = index;
		SetCustomizationData(customizationData, PhotonNetwork.LocalPlayer);
		Singleton<AchievementManager>.Instance.SetSteamStat(STEAMSTATTYPE.Cosmetic_Accessory, index);
	}

	public static void SetCharacterOutfit(int index)
	{
		if (index >= Singleton<Customization>.Instance.fits.Length)
		{
			index = 0;
		}
		CharacterCustomizationData customizationData = GetCustomizationData(PhotonNetwork.LocalPlayer);
		customizationData.currentOutfit = index;
		SetCustomizationData(customizationData, PhotonNetwork.LocalPlayer);
		Singleton<AchievementManager>.Instance.SetSteamStat(STEAMSTATTYPE.Cosmetic_Outfit, index);
	}

	public static void SetCharacterHat(int index)
	{
		if (index >= Singleton<Customization>.Instance.hats.Length)
		{
			index = 0;
		}
		CharacterCustomizationData customizationData = GetCustomizationData(PhotonNetwork.LocalPlayer);
		customizationData.currentHat = index;
		SetCustomizationData(customizationData, PhotonNetwork.LocalPlayer);
		Singleton<AchievementManager>.Instance.SetSteamStat(STEAMSTATTYPE.Cosmetic_Hat, index);
	}

	public static void SetCharacterSash(int index)
	{
		if (index >= Singleton<Customization>.Instance.sashes.Length)
		{
			index = Singleton<Customization>.Instance.sashes.Length - 1;
		}
		CharacterCustomizationData customizationData = GetCustomizationData(PhotonNetwork.LocalPlayer);
		customizationData.currentSash = index;
		SetCustomizationData(customizationData, PhotonNetwork.LocalPlayer);
		Singleton<AchievementManager>.Instance.SetSteamStat(STEAMSTATTYPE.Cosmetic_Sash, index);
	}

	public static void SetCharacterMedal(int index)
	{
		if (index >= Singleton<Customization>.Instance.medals.Length)
		{
			index = 0;
		}
		CharacterCustomizationData customizationData = GetCustomizationData(PhotonNetwork.LocalPlayer);
		customizationData.currentMedal = index;
		SetCustomizationData(customizationData, PhotonNetwork.LocalPlayer);
		Singleton<AchievementManager>.Instance.SetSteamStat(STEAMSTATTYPE.Cosmetic_Medal, index);
	}

	public void SetRandomSkinColor()
	{
		SetCharacterSkinColor(Singleton<Customization>.Instance.GetRandomUnlockedIndex(Customization.Type.Skin));
	}

	public void SetRandomEyes()
	{
		SetCharacterEyes(Singleton<Customization>.Instance.GetRandomUnlockedIndex(Customization.Type.Eyes));
	}

	public void SetRandomMouth()
	{
		SetCharacterMouth(Singleton<Customization>.Instance.GetRandomUnlockedIndex(Customization.Type.Mouth));
	}

	public void SetRandomAccessory()
	{
		SetCharacterAccessory(Singleton<Customization>.Instance.GetRandomUnlockedIndex(Customization.Type.Accessory));
	}

	public void SetRandomOutfit()
	{
		SetCharacterOutfit(Singleton<Customization>.Instance.GetRandomUnlockedIndex(Customization.Type.Fit));
	}

	public void SetRandomHat()
	{
		SetCharacterHat(Singleton<Customization>.Instance.GetRandomUnlockedIndex(Customization.Type.Hat));
	}

	public void SetRandomIdle()
	{
		if (view.IsMine)
		{
			view.RPC("SetCharacterIdle_RPC", (RpcTarget)3, new object[1] { Random.Range(0, maxIdles) });
		}
	}

	[PunRPC]
	public void CharacterDied()
	{
		for (int i = 0; i < refs.EyeRenderers.Length; i++)
		{
			refs.EyeRenderers[i].material.SetTexture(MainTex, deadEyes);
			refs.EyeRenderers[i].material.SetInt(Spin, 0);
		}
	}

	[PunRPC]
	public void CharacterPassedOut()
	{
		isPassedOut = true;
		if (!forcePresetEyes)
		{
			for (int i = 0; i < refs.EyeRenderers.Length; i++)
			{
				refs.EyeRenderers[i].material.SetTexture(MainTex, passedOutEyes);
				refs.EyeRenderers[i].material.SetInt(Spin, 1);
			}
		}
	}

	public void BecomeChicken()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected Obj, but got Unknown
		if (isCannibalizable)
		{
			return;
		}
		isCannibalizable = true;
		if (chickenTweener != null)
		{
			TweenExtensions.Kill((Tween)(object)chickenTweener, false);
		}
		ShowChicken();
		chickenTweener = (Tweener)(object)TweenSettingsExtensions.OnComplete<TweenerCore<float, float, FloatOptions>>(ShortcutExtensions.DOFloat(refs.chickenRenderer.material, 1f, Opacity, 1f), (TweenCallback)HideHuman);
		for (int i = 0; i < refs.AllRenderers.Length; i++)
		{
			for (int j = 0; j < refs.AllRenderers[i].materials.Length; j++)
			{
				ShortcutExtensions.DOFloat(refs.AllRenderers[i].materials[j], 0f, Opacity, 1f);
			}
		}
		chickenParticle.Play();
		ShortcutExtensions.DOLocalMoveY(refs.hatTransform, -4.66f, 1f, false);
	}

	public void BecomeHuman()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected Obj, but got Unknown
		if (!isCannibalizable)
		{
			return;
		}
		isCannibalizable = false;
		if (chickenTweener != null)
		{
			TweenExtensions.Kill((Tween)(object)chickenTweener, false);
		}
		chickenTweener = (Tweener)(object)TweenSettingsExtensions.OnComplete<TweenerCore<float, float, FloatOptions>>(ShortcutExtensions.DOFloat(refs.chickenRenderer.material, 0f, Opacity, 1f), (TweenCallback)HideChicken);
		ShowHuman();
		for (int i = 0; i < refs.AllRenderers.Length; i++)
		{
			for (int j = 0; j < refs.AllRenderers[i].materials.Length; j++)
			{
				ShortcutExtensions.DOFloat(refs.AllRenderers[i].materials[j], 1f, Opacity, 1f);
			}
		}
		chickenParticle.Stop();
		ShortcutExtensions.DOLocalMoveY(refs.hatTransform, -3.98f, 1f, false);
	}

	private void ShowChicken()
	{
		((Component)refs.chickenRenderer).gameObject.SetActive(true);
	}

	private void HideChicken()
	{
		((Component)refs.chickenRenderer).gameObject.SetActive(false);
	}

	private void ShowHuman()
	{
		((Component)refs.mainRenderer).gameObject.SetActive(true);
		((Component)refs.sashRenderer).gameObject.SetActive(true);
		((Component)refs.shorts).gameObject.SetActive(true);
		((Component)refs.skirt).gameObject.SetActive(true);
	}

	private void HideHuman()
	{
		((Component)refs.mainRenderer).gameObject.SetActive(false);
		((Component)refs.sashRenderer).gameObject.SetActive(false);
		((Component)refs.shorts).gameObject.SetActive(false);
		((Component)refs.skirt).gameObject.SetActive(false);
	}

	public void HideAllRenderers()
	{
		_allRenderersHidden = true;
		for (int i = 0; i < refs.AllRenderers.Length; i++)
		{
			refs.AllRenderers[i].enabled = false;
		}
		((Component)refs.hatTransform).gameObject.SetActive(false);
	}

	public void ShowAllRenderers()
	{
		_allRenderersHidden = false;
		for (int i = 0; i < refs.AllRenderers.Length; i++)
		{
			refs.AllRenderers[i].enabled = true;
		}
		((Component)refs.hatTransform).gameObject.SetActive(true);
	}

	public void PulseStatus(Color c, float intensity = 1f)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < refs.PlayerRenderers.Length; i++)
		{
			for (int j = 0; j < refs.PlayerRenderers[i].materials.Length; j++)
			{
				refs.PlayerRenderers[i].materials[j].SetColor(StatusColor, c);
				refs.PlayerRenderers[i].materials[j].SetFloat(StatusGlow, intensity);
				ShortcutExtensions.DOFloat(refs.PlayerRenderers[i].materials[j], 0f, StatusGlow, 0.5f);
			}
		}
	}

	[PunRPC]
	public void SetCharacterIdle_RPC(int index)
	{
		_character.refs.animations.SetIdle(index);
	}

	private static CharacterCustomizationData GetCustomizationData(Player player)
	{
		return GameHandler.GetService<PersistentPlayerDataService>().GetPlayerData(player).customizationData;
	}

	private static void SetCustomizationData(CharacterCustomizationData customizationData, Player player)
	{
		PersistentPlayerDataService service = GameHandler.GetService<PersistentPlayerDataService>();
		PersistentPlayerData playerData = service.GetPlayerData(player);
		playerData.customizationData = customizationData;
		service.SetPlayerData(player, playerData);
	}

	public void Update()
	{
		UpdatePetrify();
		if (_character.data.passedOut && !isPassedOut)
		{
			isPassedOut = true;
			if (view.IsMine)
			{
				view.RPC("CharacterPassedOut", (RpcTarget)3, Array.Empty<object>());
			}
		}
		if (_character.data.dead && !isDead)
		{
			isDead = true;
			ClearPetrify();
			if (view.IsMine)
			{
				view.RPC("CharacterDied", (RpcTarget)3, Array.Empty<object>());
			}
		}
	}

	private void UpdatePetrify()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (!_character.data.shouldPetrify)
		{
			if (petrifyRenderersActive)
			{
				SetPetrifyAmount(0f);
			}
			return;
		}
		if (_character.IsLocal && !petrifyStarted)
		{
			GUIManager.instance.PlayPertrifyFullFX();
			petrifyStarted = true;
			_character.refs.afflictions.fullPetrifySFX.Play();
		}
		visualPetrify = (_character.data.shouldPetrify ? _character.data.passOutValue : 0f);
		SetPetrifyAmount(visualPetrify);
	}

	private void SetPetrifyAmount(float visualPetrify)
	{
		Renderer[] stoneRenderers = refs.stoneRenderers;
		foreach (Renderer val in stoneRenderers)
		{
			if (!_character.data.shouldPetrify || visualPetrify < 0.01f)
			{
				petrifyRenderersActive = false;
				((Component)val).gameObject.SetActive(false);
			}
			else
			{
				petrifyRenderersActive = true;
				((Component)val).gameObject.SetActive(true);
				val.material.SetFloat("_Petrify", petrifyCurve.Evaluate(visualPetrify));
			}
		}
	}

	private void ClearPetrify()
	{
		Renderer[] stoneRenderers = refs.stoneRenderers;
		for (int i = 0; i < stoneRenderers.Length; i++)
		{
			((Component)stoneRenderers[i]).gameObject.SetActive(false);
		}
	}

	public void OnRevive()
	{
		if (view.IsMine)
		{
			view.RPC("OnRevive_RPC", (RpcTarget)3, Array.Empty<object>());
		}
	}

	[PunRPC]
	public void OnRevive_RPC()
	{
		isDead = false;
		isPassedOut = false;
		if (!forcePresetEyes)
		{
			for (int i = 0; i < refs.EyeRenderers.Length; i++)
			{
				refs.EyeRenderers[i].material.SetTexture(MainTex, CurrentEyeTexture);
				refs.EyeRenderers[i].material.SetInt(Spin, 0);
			}
		}
	}
}
