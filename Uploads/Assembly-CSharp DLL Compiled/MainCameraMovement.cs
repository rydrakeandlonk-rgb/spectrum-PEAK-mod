using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;
using Zorro.Core;
using Zorro.Settings;

[DefaultExecutionOrder(500)]
public class MainCameraMovement : Singleton<MainCameraMovement>
{
	private float currentFov;

	private float currentForwardOffset = 0.5f;

	private MainCamera cam;

	private FovSetting fovSetting;

	private ExtraFovSetting extraFovSetting;

	public float characterPovLerpRate = 5f;

	public float characterPovMaxDistance = 0.1f;

	private bool isSpectating;

	internal bool isGodCam;

	public GodCam godcam;

	private float defaultSpectateZoom = 2.5f;

	private float spectateZoom = 2f;

	public float spectateZoomMin = 1f;

	public float spectateZoomMax = 5f;

	public float spectateZoomButtonSpeed = 30f;

	private bool isRocketing;

	private float sinceSwitch;

	private float ragdollCam;

	private Quaternion physicsRot;

	private Vector3 targetPlayerPovPosition;

	public static Character specCharacter { get; protected set; }

	public static bool IsSpectating => Singleton<MainCameraMovement>.Instance.isSpectating;

	private void Start()
	{
		cam = ((Component)this).GetComponent<MainCamera>();
		currentFov = cam.cam.fieldOfView;
		fovSetting = GameHandler.Instance.SettingsHandler.GetSetting<FovSetting>();
		extraFovSetting = GameHandler.Instance.SettingsHandler.GetSetting<ExtraFovSetting>();
	}

	private void LateUpdate()
	{
		if (isGodCam)
		{
			GUIManager.instance.blurVolume.weight = 1f;
			godcam.Update(((Component)this).transform, cam);
			return;
		}
		godcam.Reset();
		GUIManager.instance.blurVolume.weight = 0f;
		UpdateVariables();
		if (Object.op_Implicit((Object)(object)cam.camOverride))
		{
			OverrideCam();
			return;
		}
		if (Object.op_Implicit((Object)(object)Character.localCharacter) && Character.localCharacter.data.fullyPassedOut)
		{
			Spectate(useGhost: true);
			if (!isSpectating)
			{
				StartSpectate();
			}
			return;
		}
		if (isRocketing)
		{
			Spectate(useGhost: false);
			return;
		}
		if (isSpectating)
		{
			StopSpectating();
		}
		specCharacter = null;
		CharacterCam();
	}

	public void StartRocketing()
	{
		isRocketing = true;
		specCharacter = Character.localCharacter;
		StartSpectate();
		spectateZoom = spectateZoomMax;
	}

	public void StopRocketing()
	{
		isRocketing = false;
		specCharacter = null;
		StopSpectating();
	}

	private void StartSpectate()
	{
		isSpectating = true;
		spectateZoom = defaultSpectateZoom;
	}

	private void StopSpectating()
	{
		isSpectating = false;
		specCharacter = null;
		if ((Object)(object)Character.localCharacter.Ghost != (Object)null)
		{
			PhotonNetwork.Destroy(((Component)Character.localCharacter.Ghost).gameObject);
		}
	}

	private void UpdateVariables()
	{
		sinceSwitch += Time.deltaTime;
	}

	private void Spectate(bool useGhost)
	{
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		if (!HandleSpecSelection())
		{
			return;
		}
		if (useGhost)
		{
			PlayerGhost playerGhost = Character.localCharacter.Ghost;
			if ((Object)(object)playerGhost == (Object)null && Character.localCharacter.data.dead)
			{
				playerGhost = PhotonNetwork.Instantiate("PlayerGhost", Vector3.zero, Quaternion.identity, (byte)0, (object[])null).GetComponent<PlayerGhost>();
				playerGhost.m_view.RPC("RPCA_InitGhost", (RpcTarget)3, new object[2]
				{
					Character.localCharacter.refs.view,
					specCharacter.refs.view
				});
			}
			if (Object.op_Implicit((Object)(object)playerGhost) && (Object)(object)playerGhost.m_target != (Object)(object)specCharacter)
			{
				playerGhost.m_view.RPC("RPCA_SetTarget", (RpcTarget)3, new object[1] { specCharacter.refs.view });
			}
		}
		((Component)this).transform.position = specCharacter.GetSpectatePosition();
		Vector3 lookDirection = specCharacter.data.lookDirection;
		if ((Object)(object)Character.localCharacter != (Object)null)
		{
			lookDirection = Character.localCharacter.data.lookDirection;
		}
		((Component)this).transform.rotation = Quaternion.LookRotation(lookDirection);
		spectateZoom += Character.localCharacter.input.scrollInput * -0.5f;
		if (Character.localCharacter.input.scrollForwardIsPressed)
		{
			spectateZoom -= spectateZoomButtonSpeed * Time.deltaTime;
		}
		else if (Character.localCharacter.input.scrollBackwardIsPressed)
		{
			spectateZoom += spectateZoomButtonSpeed * Time.deltaTime;
		}
		spectateZoom = Mathf.Clamp(spectateZoom, spectateZoomMin, spectateZoomMax);
		Character.localCharacter.data.spectateZoom = Mathf.Lerp(Character.localCharacter.data.spectateZoom, spectateZoom, Time.deltaTime * 5f);
		Transform transform = ((Component)this).transform;
		transform.position += ((Component)this).transform.TransformDirection(new Vector3(0f, 0.5f, -1f * Character.localCharacter.data.spectateZoom));
	}

	private bool HandleSpecSelection()
	{
		if (Object.op_Implicit((Object)(object)specCharacter) && !specCharacter.data.canBeSpectated)
		{
			specCharacter = null;
		}
		if ((Object)(object)specCharacter == (Object)null)
		{
			GetSpecPlayer();
		}
		if ((Object)(object)specCharacter == (Object)null)
		{
			return false;
		}
		if (specCharacter == Character.localCharacter)
		{
			return true;
		}
		if (Character.localCharacter.input.spectateLeftWasPressed && sinceSwitch > 0.2f)
		{
			Transitions.instance.PlayTransition(TransitionType.SpectateSwitch, SwapSpecPlayerLeft, 5f, 5f);
			sinceSwitch = 0f;
		}
		if (Character.localCharacter.input.spectateRightWasPressed && sinceSwitch > 0.2f)
		{
			Transitions.instance.PlayTransition(TransitionType.SpectateSwitch, SwapSpecPlayerRight, 5f, 5f);
			sinceSwitch = 0f;
		}
		if ((Object)(object)specCharacter == (Object)null)
		{
			return false;
		}
		return true;
	}

	public void SwapSpecPlayerLeft()
	{
		SwapSpecPlayer(-1);
	}

	public void SwapSpecPlayerRight()
	{
		SwapSpecPlayer(1);
	}

	private void SwapSpecPlayer(int add)
	{
		List<Character> list = new List<Character>();
		foreach (Character allPlayerCharacter in PlayerHandler.GetAllPlayerCharacters())
		{
			if (allPlayerCharacter.data.canBeSpectated && !allPlayerCharacter.isBot)
			{
				list.Add(allPlayerCharacter);
			}
		}
		if (list.Count == 0)
		{
			specCharacter = null;
		}
		else if (!((Object)(object)specCharacter == (Object)null))
		{
			int playerListID = specCharacter.GetPlayerListID(list);
			playerListID += add;
			if (playerListID < 0)
			{
				playerListID = list.Count - 1;
			}
			if (playerListID >= list.Count)
			{
				playerListID = 0;
			}
			specCharacter = list[playerListID];
		}
	}

	private void GetSpecPlayer()
	{
		List<Character> allPlayerCharacters = PlayerHandler.GetAllPlayerCharacters();
		if (allPlayerCharacters.Count == 0)
		{
			return;
		}
		if (Character.localCharacter.data.canBeSpectated)
		{
			specCharacter = Character.localCharacter;
			return;
		}
		for (int i = 0; i < allPlayerCharacters.Count; i++)
		{
			if (allPlayerCharacters[i].data.canBeSpectated && !allPlayerCharacters[i].isBot)
			{
				specCharacter = allPlayerCharacters[i];
				break;
			}
		}
	}

	private void CharacterCam()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)Character.localCharacter == (Object)null)
		{
			return;
		}
		cam.cam.fieldOfView = GetFov();
		if ((Object)(object)Character.localCharacter == (Object)null || (Object)(object)Character.localCharacter == (Object)null)
		{
			return;
		}
		if (Character.localCharacter.data.lookDirection != Vector3.zero)
		{
			((Component)this).transform.rotation = Quaternion.LookRotation(Character.localCharacter.data.lookDirection);
			float num = 1f - Character.localCharacter.data.currentRagdollControll;
			if (num > ragdollCam)
			{
				ragdollCam = Mathf.Lerp(ragdollCam, num, Time.deltaTime * 5f);
			}
			else
			{
				ragdollCam = Mathf.Lerp(ragdollCam, num, Time.deltaTime * 0.5f);
			}
			physicsRot = Quaternion.Lerp(physicsRot, ((Component)Character.localCharacter.GetBodypartRig(BodypartType.Head)).transform.rotation, Time.deltaTime * 10f);
			((Component)this).transform.rotation = Quaternion.Lerp(((Component)this).transform.rotation, physicsRot, ragdollCam);
			((Component)this).transform.Rotate(GamefeelHandler.instance.GetRotation(), (Space)0);
		}
		Vector3 cameraPos = Character.localCharacter.GetCameraPos(GetHeadOffset());
		Vector3 position = Character.localCharacter.GetBodypart(BodypartType.Torso).transform.position;
		targetPlayerPovPosition = Vector3.Lerp(cameraPos, position, ragdollCam);
		if (Vector3.Distance(((Component)this).transform.position, targetPlayerPovPosition) > characterPovMaxDistance)
		{
			Transform transform = ((Component)this).transform;
			Vector3 val = targetPlayerPovPosition;
			Vector3 val2 = ((Component)this).transform.position - targetPlayerPovPosition;
			transform.position = val + val2.normalized * characterPovMaxDistance;
		}
		((Component)this).transform.position = Vector3.Lerp(((Component)this).transform.position, targetPlayerPovPosition, Time.deltaTime * characterPovLerpRate);
	}

	private void OverrideCam()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		cam.cam.fieldOfView = cam.camOverride.fov;
		((Component)cam).transform.SetPositionAndRotation(((Component)cam.camOverride).transform.position, ((Component)cam.camOverride).transform.rotation);
	}

	private float GetHeadOffset()
	{
		if (Character.localCharacter.data.isClimbing)
		{
			currentForwardOffset = Mathf.Lerp(currentForwardOffset, -0.5f, Time.deltaTime * 5f);
		}
		else
		{
			currentForwardOffset = Mathf.Lerp(currentForwardOffset, -0.5f, Time.deltaTime * 5f);
		}
		return currentForwardOffset;
	}

	private float GetFov()
	{
		float num = ((FloatSetting)fovSetting).Value;
		if (num < 60f)
		{
			num = 70f;
		}
		if ((Object)(object)Character.localCharacter == (Object)null)
		{
			return num;
		}
		currentFov = Mathf.Lerp(currentFov, num + (Character.localCharacter.data.isClimbing ? ((FloatSetting)extraFovSetting).Value : 0f), Time.deltaTime * 5f);
		return currentFov;
	}
}
