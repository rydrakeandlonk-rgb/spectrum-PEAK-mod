using System.Collections;
using Peak;
using Peak.Island;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;
using Zorro.Core;

public class GhostFire : GloomSafeZone, IInteractibleConstant, IInteractible
{
	public bool startLit;

	public Animator anim;

	public GameObject litPrefab;

	public float timeToLight;

	public string displayNameIndex;

	public string interactPromptIndex;

	public const int ACHIEVEMENT_LIT_COUNT = 5;

	public bool holdOnFinish => false;

	private void OnDrawGizmosSelected()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.cyan;
		Gizmos.DrawWireSphere(((Component)this).transform.position, visualRadius);
		Gizmos.color = Color.blue;
		Gizmos.DrawWireSphere(((Component)this).transform.position, visualRadius + falloff);
		Gizmos.color = Color.magenta;
		Gizmos.DrawWireSphere(((Component)this).transform.position, statusProtectionRadius);
	}

	public void Start()
	{
		isLit = startLit;
		litPrefab.SetActive(isLit);
	}

	public override void OnPlayerEnteredRoom(Player newPlayer)
	{
		if (((MonoBehaviourPun)this).photonView.IsMine)
		{
			((MonoBehaviourPun)this).photonView.RPC("RPC_SetLit", newPlayer, new object[1] { isLit });
		}
	}

	protected override void SetLit(bool lit)
	{
		litPrefab.SetActive(lit);
	}

	[PunRPC]
	private void RPC_SetLit(bool lit)
	{
		isLit = lit;
		anim.SetTrigger("isLit");
		RavenPerch componentInChildren = ((Component)this).GetComponentInChildren<RavenPerch>();
		if ((Object)(object)componentInChildren != (Object)null)
		{
			componentInChildren.SpawnsBlocked = true;
		}
		((MonoBehaviour)this).StartCoroutine(SafeZoneShaderRoutine());
		CheckAchievement();
		static IEnumerator SafeZoneShaderRoutine()
		{
			float t = 0f;
			while (t < 1f)
			{
				t += Time.deltaTime;
				Shader.SetGlobalFloat("GloomSafeZoneAmount", t);
				yield return null;
			}
		}
	}

	public void LightFire()
	{
		((MonoBehaviourPun)this).photonView.RPC("RPC_SetLit", (RpcTarget)0, new object[1] { true });
	}

	public void CheckAchievement()
	{
		int num = 0;
		foreach (GloomSafeZone aLL_GLOOM_SAFE_ZONE in GloomSafeZone.ALL_GLOOM_SAFE_ZONES)
		{
			GhostFire ghostFire = aLL_GLOOM_SAFE_ZONE as GhostFire;
			if (Object.op_Implicit((Object)(object)ghostFire) && ghostFire.isLit)
			{
				num++;
			}
		}
		if (num >= 5)
		{
			Singleton<AchievementManager>.Instance.ThrowAchievement(ACHIEVEMENTTYPE.BellringerBadge);
		}
	}

	public bool IsInteractible(Character interactor)
	{
		return !isLit;
	}

	public void Interact(Character interactor)
	{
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
		return LocalizedText.GetText(interactPromptIndex);
	}

	public string GetName()
	{
		return LocalizedText.GetText(displayNameIndex);
	}

	public bool IsConstantlyInteractable(Character interactor)
	{
		return !isLit;
	}

	public float GetInteractTime(Character interactor)
	{
		return timeToLight;
	}

	public void Interact_CastFinished(Character interactor)
	{
		LightFire();
	}

	public void CancelCast(Character interactor)
	{
	}

	public void ReleaseInteract(Character interactor)
	{
	}
}
