using UnityEngine;
using UnityEngine.Rendering;

namespace Peak;

public class PeakGatePortal : MonoBehaviour, IInteractibleConstant, IInteractible
{
	public SFX_Instance teleportInstance;

	public AudioSource shakeSFX;

	public float shakeAmount = 1f;

	private bool interacting;

	private bool finished;

	public Volume warpPost;

	public Volume warpPost2;

	public AnimationCurve warpPost2Curve;

	private float progress;

	public bool holdOnFinish { get; }

	public bool IsInteractible(Character interactor)
	{
		return true;
	}

	public void Interact(Character interactor)
	{
		interacting = true;
	}

	public void HoverEnter()
	{
	}

	public void HoverExit()
	{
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
		return LocalizedText.GetText("ACTION_ENTER");
	}

	public string GetName()
	{
		return LocalizedText.GetText("NAME_PEAKPORTAL");
	}

	public bool IsConstantlyInteractable(Character interactor)
	{
		return true;
	}

	public float GetInteractTime(Character interactor)
	{
		return 2f;
	}

	public void Interact_CastFinished(Character interactor)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (!finished)
		{
			teleportInstance.Play();
			interactor.EndGame();
			finished = true;
		}
	}

	public void CancelCast(Character interactor)
	{
		interacting = false;
	}

	public void ReleaseInteract(Character interactor)
	{
	}

	private void Update()
	{
		((Behaviour)warpPost).enabled = warpPost.weight > 0.01f;
		((Behaviour)warpPost2).enabled = warpPost2.weight > 0.01f;
		if (warpPost2.weight >= 1f)
		{
			warpPost.weight = 0f;
		}
		else
		{
			warpPost.weight = Mathf.Lerp(warpPost.weight, progress, Time.deltaTime * 10f);
		}
		warpPost2.weight = warpPost2Curve.Evaluate(warpPost.weight);
		if (interacting)
		{
			progress += Time.deltaTime / 2f;
			progress = Mathf.Clamp01(progress);
		}
		else
		{
			progress -= Time.deltaTime * 2f;
			progress = Mathf.Clamp01(progress);
		}
		Shake();
		shakeSFX.volume = progress / 2f;
		shakeSFX.pitch = 1f + progress;
	}

	protected void Shake()
	{
		if (interacting)
		{
			GamefeelHandler.instance.AddPerlinShake(warpPost.weight * shakeAmount * Time.deltaTime * 100f);
		}
	}
}
