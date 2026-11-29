using System;
using System.Collections;
using Photon.Pun;
using Steamworks;
using UnityEngine;
using UnityEngine.UI;

public class AirportPhotoboothKiosk : MonoBehaviour, IInteractible
{
	public PhotonView view;

	public Camera displayCamera;

	public Camera actualCamera;

	public Animator anim;

	private MaterialPropertyBlock mpb;

	public GameObject photoCanvas;

	public GameObject screen;

	public RenderTexture[] photoTextures;

	public Image flashImage;

	public Image photosensitiveFlashImage;

	public Transform insidePlaneTf;

	public RenderTexture[] pS5PhotoTextures;

	public Material screenMaterial;

	public RawImage[] photoboothImages;

	public Light spotLight;

	public GameObject lightGlow;

	private bool inPhotobooth;

	private MeshRenderer[] _mr;

	private bool takingPhoto;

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
		((Behaviour)flashImage).enabled = !GUIManager.instance.photosensitivity;
		((Behaviour)photosensitiveFlashImage).enabled = GUIManager.instance.photosensitivity;
		((Behaviour)spotLight).enabled = false;
		lightGlow.SetActive(false);
	}

	private void Update()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		inPhotobooth = (Object)(object)Character.localCharacter != (Object)null && Character.localCharacter.Center.x < insidePlaneTf.position.x;
		((Behaviour)displayCamera).enabled = inPhotobooth;
		screen.SetActive(inPhotobooth);
	}

	public void Interact(Character interactor)
	{
		if (!takingPhoto)
		{
			view.RPC("InteractRPC", (RpcTarget)0, Array.Empty<object>());
		}
	}

	[PunRPC]
	private void InteractRPC()
	{
		takingPhoto = true;
		((MonoBehaviour)this).StartCoroutine(PhotoboothRoutine());
	}

	private IEnumerator PhotoboothRoutine()
	{
		((Behaviour)spotLight).enabled = true;
		lightGlow.SetActive(true);
		anim.SetTrigger("Start");
		yield return (object)new WaitForSeconds(3f);
		actualCamera.targetTexture = photoTextures[0];
		actualCamera.Render();
		yield return (object)new WaitForSeconds(1f);
		anim.SetTrigger("Start");
		yield return (object)new WaitForSeconds(3f);
		actualCamera.targetTexture = photoTextures[1];
		actualCamera.Render();
		yield return (object)new WaitForSeconds(1f);
		anim.SetTrigger("Start");
		yield return (object)new WaitForSeconds(3f);
		actualCamera.targetTexture = photoTextures[2];
		actualCamera.Render();
		yield return (object)new WaitForSeconds(1f);
		anim.SetTrigger("Start");
		yield return (object)new WaitForSeconds(3f);
		actualCamera.targetTexture = photoTextures[3];
		actualCamera.Render();
		yield return (object)new WaitForSeconds(1f);
		((Behaviour)spotLight).enabled = false;
		lightGlow.SetActive(false);
		if (inPhotobooth)
		{
			photoCanvas.SetActive(true);
			yield return (object)new WaitForSeconds(3f);
			SteamScreenshots.TriggerScreenshot();
			takingPhoto = false;
			yield return (object)new WaitForSeconds(2f);
			photoCanvas.SetActive(false);
		}
		else
		{
			yield return (object)new WaitForSeconds(5f);
			takingPhoto = false;
		}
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
		return LocalizedText.GetText("START2");
	}

	public string GetName()
	{
		return LocalizedText.GetText("PHOTOBOOTH");
	}
}
