using Peak.Network;
using Photon.Pun;
using UnityEngine;
using Zorro.Core;

public class AirportCheckInKiosk : MonoBehaviourPun, IInteractibleConstant, IInteractible
{
	public float interactTime;

	private MaterialPropertyBlock mpb;

	private MeshRenderer[] _mr;

	private MeshRenderer[] meshRenderers
	{
		get
		{
			if (_mr == null)
			{
				_mr = ((Component)this).GetComponentsInChildren<MeshRenderer>();
				MonoBehaviour.print((object)_mr.Length);
			}
			return _mr;
		}
		set
		{
			_mr = value;
		}
	}

	public bool holdOnFinish { get; }

	public bool IsInteractible(Character interactor)
	{
		return true;
	}

	public void Awake()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		mpb = new MaterialPropertyBlock();
	}

	private void Start()
	{
		_ = GameHandler.GetService<NextLevelService>().Data.IsSome;
		GameHandler.GetService<RichPresenceService>().SetState(RichPresenceState.Status_Airport);
	}

	public void Interact(Character interactor)
	{
	}

	public void HoverEnter()
	{
		if (mpb == null)
		{
			return;
		}
		mpb.SetFloat(Item.PROPERTY_INTERACTABLE, 1f);
		for (int i = 0; i < meshRenderers.Length; i++)
		{
			if ((Object)(object)meshRenderers[i] != (Object)null)
			{
				((Renderer)meshRenderers[i]).SetPropertyBlock(mpb);
			}
		}
	}

	public void HoverExit()
	{
		if (mpb != null)
		{
			mpb.SetFloat(Item.PROPERTY_INTERACTABLE, 0f);
			for (int i = 0; i < meshRenderers.Length; i++)
			{
				((Renderer)meshRenderers[i]).SetPropertyBlock(mpb);
			}
		}
	}

	public Vector3 Center()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ((Component)this).transform.position;
	}

	public Transform GetTransform()
	{
		return ((Component)this).transform;
	}

	public string GetInteractionText()
	{
		return LocalizedText.GetText("BOARDFLIGHT");
	}

	public string GetName()
	{
		return LocalizedText.GetText("GATEKIOSK");
	}

	public bool IsConstantlyInteractable(Character interactor)
	{
		return IsInteractible(interactor);
	}

	public float GetInteractTime(Character interactor)
	{
		return interactTime;
	}

	public void Interact_CastFinished(Character interactor)
	{
		GUIManager.instance.boardingPass.Open();
		GUIManager.instance.boardingPass.kiosk = this;
	}

	public void StartGame(int ascent)
	{
		if (!LoadingScreenHandler.loading)
		{
			byte[] serializedRunSettings = RunSettings.GetSerializedRunSettings();
			((MonoBehaviourPun)this).photonView.RPC("LoadIslandMaster", (RpcTarget)2, new object[2] { ascent, serializedRunSettings });
		}
	}

	public void CancelCast(Character interactor)
	{
	}

	public void ReleaseInteract(Character interactor)
	{
	}

	[PunRPC]
	public void LoadIslandMaster(int ascent, byte[] serializedRunSettings)
	{
		if (NetCode.Session.IsHost)
		{
			NextLevelService service = GameHandler.GetService<NextLevelService>();
			string text = "WilIsland";
			int nextLevelIndexOrFallback = service.NextLevelIndexOrFallback;
			text = SingletonAsset<MapBaker>.Instance.GetLevel(nextLevelIndexOrFallback + NextLevelService.debugLevelIndexOffset);
			if (string.IsNullOrEmpty(text))
			{
				text = "WilIsland";
			}
			((MonoBehaviourPun)this).photonView.RPC("BeginIslandLoadRPC", (RpcTarget)0, new object[3] { text, ascent, serializedRunSettings });
		}
	}

	[PunRPC]
	public void BeginIslandLoadRPC(string sceneName, int ascent, byte[] serializedRunSettings)
	{
		MenuWindow.CloseAllWindows();
		GameHandler.AddStatus<SceneSwitchingStatus>(new SceneSwitchingStatus());
		Ascents.currentAscent = ascent;
		GameUtils.ApplySerializedRunSettings(serializedRunSettings);
		RetrievableResourceSingleton<LoadingScreenHandler>.Instance.Load(LoadingScreen.LoadingScreenType.Plane, null, RetrievableResourceSingleton<LoadingScreenHandler>.Instance.LoadSceneProcess(sceneName, networked: true, yieldForCharacterSpawn: true, 0f));
	}
}
