using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Peak;
using Photon.Pun;
using Sirenix.Serialization;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Zorro.Core;
using Zorro.Settings;

public class Guidebook : Item
{
	public static int BASETEX = Shader.PropertyToID("_BaseTexture");

	public bool isSinglePage;

	public GuidebookData.GUIDEBOOKPAGEFLAGS pageFlag;

	public GuidebookData.GUIDEBOOKPAGEFLAGS requiredSeenPagesToSpawn;

	public int requiredSeenPagesCountToSpawn;

	public int minimumSegment;

	public bool requireBiomeType;

	public float minSpawnHeight;

	public Biome.BiomeType requiredBiome;

	public Animator anim;

	public int currentPageSet;

	[FormerlySerializedAs("pages")]
	[PreviouslySerializedAs("pages")]
	public List<GuidebookSpread> pageSpreads;

	public Camera renderCamera;

	public CanvasScaler canvasScaler;

	public Texture currentRenderTexture;

	public Texture lastRenderTexture;

	public Renderer[] pageRenderers;

	public Transform bookTransform;

	public float readingDistance = 0.4f;

	public Collider coll;

	[HideInInspector]
	public bool isOpen;

	public RenderTexture guidebookRenderTexture;

	private int currentlyVisibleLeftPageIndex;

	private int currentlyVisibleRightPageIndex;

	private int nextVisibleLeftPageIndex;

	private int nextVisibleRightPageIndex;

	public override void OnEnable()
	{
		base.OnEnable();
		if (SettingsHandler.Instance != null && ((EnumSetting<RenderScaleSetting.RenderScaleQuality>)SettingsHandler.Instance.GetSetting<RenderScaleSetting>()).Value == RenderScaleSetting.RenderScaleQuality.Low)
		{
			canvasScaler.scaleFactor = 2f;
			currentRenderTexture.width = 3600;
			currentRenderTexture.height = 1800;
			lastRenderTexture.width = 3600;
			lastRenderTexture.height = 1800;
		}
		else
		{
			canvasScaler.scaleFactor = 1f;
			currentRenderTexture.width = 1800;
			currentRenderTexture.height = 900;
			lastRenderTexture.width = 1800;
			lastRenderTexture.height = 900;
		}
		if (isSinglePage)
		{
			((MonoBehaviour)this).Invoke("OpenSinglePage", 0.01f);
		}
	}

	private void OpenSinglePage()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		RenderTexture val = new RenderTexture(guidebookRenderTexture);
		val.Create();
		guidebookRenderTexture = val;
		currentRenderTexture = (Texture)(object)val;
		renderCamera.targetTexture = guidebookRenderTexture;
		if (itemState == ItemState.InBackpack)
		{
			((Component)canvasScaler).gameObject.SetActive(false);
		}
		currentlyVisibleLeftPageIndex = 2;
		currentlyVisibleRightPageIndex = 3;
		nextVisibleLeftPageIndex = 0;
		nextVisibleRightPageIndex = 1;
		UpdatePageDisplay();
		for (int i = 0; i < pageRenderers.Length; i++)
		{
			pageRenderers[i].material.SetTexture(BASETEX, currentRenderTexture);
		}
	}

	public override void OnDisable()
	{
		base.OnDisable();
		if (isSinglePage)
		{
			Object.Destroy((Object)(object)renderCamera.targetTexture);
		}
	}

	internal void ToggleGuidebook()
	{
		if (((MonoBehaviourPun)this).photonView.IsMine)
		{
			((MonoBehaviourPun)this).photonView.RPC("ToggleGuidebook_RPC", (RpcTarget)0, new object[1] { !isOpen });
		}
	}

	[PunRPC]
	public void ToggleGuidebook_RPC(bool open)
	{
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		isOpen = open;
		if (isOpen)
		{
			if (!isSinglePage)
			{
				anim.Play("Open", 0, 0f);
			}
			coll.enabled = false;
			renderCamera.targetTexture = guidebookRenderTexture;
			currentlyVisibleLeftPageIndex = 2;
			currentlyVisibleRightPageIndex = 3;
			nextVisibleLeftPageIndex = 0;
			nextVisibleRightPageIndex = 1;
			UpdatePageDisplay();
			for (int i = 0; i < pageRenderers.Length; i++)
			{
				pageRenderers[i].material.SetTexture(BASETEX, currentRenderTexture);
			}
			if (((MonoBehaviourPun)this).photonView.IsMine && isSinglePage)
			{
				Singleton<AchievementManager>.Instance.TriggerSeenGuidebookPage(pageFlag);
			}
		}
		else
		{
			if (!isSinglePage)
			{
				anim.Play("Close", 0, 0f);
			}
			coll.enabled = true;
			ShortcutExtensions.DOLocalMove(bookTransform, Vector3.zero, 0.25f, false);
			ShortcutExtensions.DOLocalRotate(bookTransform, Vector3.zero, 0.25f, (RotateMode)0);
			for (int j = 0; j < pageRenderers.Length; j++)
			{
				pageRenderers[j].material.SetTexture(BASETEX, currentRenderTexture);
			}
		}
	}

	private void LateUpdate()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		if (isOpen && holderCharacter.IsLocal)
		{
			bookTransform.position = Vector3.Lerp(bookTransform.position, ((Component)MainCamera.instance.cam).transform.position + ((Component)MainCamera.instance.cam).transform.forward * readingDistance, Time.deltaTime * 10f);
			bookTransform.forward = ((Component)MainCamera.instance.cam).transform.forward;
		}
	}

	private void PopulatePages()
	{
		pageSpreads = ((Component)this).GetComponentsInChildren<GuidebookSpread>(true).ToList();
	}

	private void PopulatePageNumbers()
	{
		for (int i = 0; i < pageSpreads.Count; i++)
		{
		}
	}

	internal void FlipPageRight()
	{
		if (((MonoBehaviourPun)this).photonView.IsMine && currentPageSet < pageSpreads.Count - 1)
		{
			currentPageSet++;
			((MonoBehaviourPun)this).photonView.RPC("FlipPage_RPC", (RpcTarget)0, new object[2] { currentPageSet, false });
		}
	}

	internal void FlipPageLeft()
	{
		if (((MonoBehaviourPun)this).photonView.IsMine && currentPageSet >= 1)
		{
			currentPageSet--;
			((MonoBehaviourPun)this).photonView.RPC("FlipPage_RPC", (RpcTarget)0, new object[2] { currentPageSet, true });
		}
	}

	[PunRPC]
	public void FlipPage_RPC(int currentPage, bool left)
	{
		currentlyVisibleLeftPageIndex = 2;
		currentlyVisibleRightPageIndex = 3;
		if (left)
		{
			nextVisibleLeftPageIndex = 0;
			nextVisibleRightPageIndex = 1;
			anim.Play("Guidebook_FlipLeft", 0, 0f);
		}
		else
		{
			nextVisibleLeftPageIndex = 4;
			nextVisibleRightPageIndex = 5;
			anim.Play("Guidebook_FlipRight", 0, 0f);
		}
		currentPageSet = currentPage;
		UpdatePageDisplay();
	}

	private void UpdatePageDisplay()
	{
		Graphics.CopyTexture(currentRenderTexture, lastRenderTexture);
		for (int i = 0; i < pageSpreads.Count; i++)
		{
			((Component)pageSpreads[i]).gameObject.SetActive(i == currentPageSet);
		}
		renderCamera.Render();
		pageRenderers[currentlyVisibleLeftPageIndex].material.SetTexture(BASETEX, lastRenderTexture);
		pageRenderers[currentlyVisibleRightPageIndex].material.SetTexture(BASETEX, lastRenderTexture);
		pageRenderers[nextVisibleLeftPageIndex].material.SetTexture(BASETEX, currentRenderTexture);
		pageRenderers[nextVisibleRightPageIndex].material.SetTexture(BASETEX, currentRenderTexture);
	}

	public bool GuidebookPageValid(Vector3 position)
	{
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		if (!isSinglePage)
		{
			return false;
		}
		if (requiredSeenPagesToSpawn != GuidebookData.GUIDEBOOKPAGEFLAGS.None)
		{
			GuidebookData guidebookData = Singleton<AchievementManager>.Instance.guidebookData;
			if (guidebookData == null || !guidebookData.HasInitialized)
			{
				Debug.LogError((object)"Attempted to check guidebook page validity but we haven't initialized the guidebook!! We'll delete the scroll on accident or not register the achievement progress correctly.");
			}
			foreach (GuidebookData.GUIDEBOOKPAGEFLAGS value in Enum.GetValues(typeof(GuidebookData.GUIDEBOOKPAGEFLAGS)))
			{
				if (requiredSeenPagesToSpawn.HasFlag(value) && !Singleton<AchievementManager>.Instance.guidebookData.IsPageSeen(value))
				{
					return false;
				}
			}
		}
		if (requiredSeenPagesCountToSpawn > 0 && Singleton<AchievementManager>.Instance.guidebookData.CountPagesSeen() < requiredSeenPagesCountToSpawn)
		{
			return false;
		}
		if (minimumSegment > 0 && Object.op_Implicit((Object)(object)Singleton<MapHandler>.Instance) && Campfire.GetClosestCampfireNextSegment(position) < minimumSegment)
		{
			return false;
		}
		if (requireBiomeType && Campfire.GetClosestCampfireNextBiome(position) != requiredBiome)
		{
			return false;
		}
		if (minSpawnHeight > 0f && position.y < minSpawnHeight)
		{
			return false;
		}
		return true;
	}
}
