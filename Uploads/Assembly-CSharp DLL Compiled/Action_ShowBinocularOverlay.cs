using Photon.Pun;
using UnityEngine;
using Zorro.Core;

public class Action_ShowBinocularOverlay : ItemAction
{
	public bool binocularsActive;

	public CameraOverride cameraOverride;

	public ItemRenderFeatureManager featureManager;

	public bool isProp;

	private void Update()
	{
		if (binocularsActive && !isProp)
		{
			TestLookAtSun();
		}
	}

	public override void RunAction()
	{
		binocularsActive = !binocularsActive;
		if (!isProp)
		{
			featureManager.setFeatureActive(binocularsActive);
			MainCamera.instance.SetCameraOverride(binocularsActive ? cameraOverride : null);
		}
		((MonoBehaviourPun)item).photonView.RPC("ToggleUseRPC", (RpcTarget)0, new object[1] { binocularsActive });
	}

	[PunRPC]
	private void ToggleUseRPC(bool open)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		item.defaultPos = new Vector3(item.defaultPos.x, (float)(open ? 1 : 0), item.defaultPos.z);
	}

	private void TestLookAtSun()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)Character.localCharacter == (Object)null || Singleton<MapHandler>.Instance.GetCurrentBiome() != Biome.BiomeType.Mesa || DayNightManager.instance.sun.intensity < 5f)
		{
			return;
		}
		Transform transform = ((Component)DayNightManager.instance.sun).transform;
		if (!(Vector3.Angle(((Component)MainCamera.instance).transform.forward, -transform.forward) > 10f))
		{
			RaycastHit val = HelperFunctions.LineCheck(Character.localCharacter.Center + transform.forward * -1000f, Character.localCharacter.Center, HelperFunctions.LayerType.AllPhysical, 0f, (QueryTriggerInteraction)1);
			if ((Object)(object)val.transform == (Object)null || (Object)(object)val.transform.root == (Object)(object)((Component)Character.localCharacter).transform.root)
			{
				Singleton<AchievementManager>.Instance.ThrowAchievement(ACHIEVEMENTTYPE.AstronomyBadge);
			}
		}
	}
}
