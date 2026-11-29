using System;
using Photon.Pun;
using UnityEngine;
using Zorro.Settings;

public class Looker : MonoBehaviour
{
	public GameObject guy;

	private Animator anim;

	private Transform pivot;

	private float untilSwitch;

	private bool neverReturn;

	private float selfDestructCounter = 3f;

	private bool isActive;

	private PhotonView view;

	private bool hasChecked;

	private float hasLookedAtMeFor;

	private void Start()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		anim = ((Component)this).GetComponent<Animator>();
		pivot = ((Component)this).transform.Find("Pivot");
		SetRandomSwitch();
		view = ((Component)this).GetComponent<PhotonView>();
		if ((int)((EnumSetting<OffOnMode>)(object)GameHandler.Instance.SettingsHandler.GetSetting<LookerSetting>()).Value == 0)
		{
			guy.SetActive(false);
		}
	}

	private void ToggleLookers()
	{
		Looker[] componentsInChildren = ((Component)((Component)this).transform.parent).GetComponentsInChildren<Looker>();
		int num = Random.Range(0, componentsInChildren.Length);
		if (Random.value < 0.95f)
		{
			num = -1;
		}
		Looker[] array = componentsInChildren;
		foreach (Looker looker in array)
		{
			if (((Component)looker).transform.GetSiblingIndex() != num)
			{
				looker.view.RPC("RPCA_DisableLooker", (RpcTarget)3, Array.Empty<object>());
			}
		}
	}

	[PunRPC]
	public void RPCA_DisableLooker()
	{
		((Component)this).gameObject.SetActive(false);
	}

	private void SetRandomSwitch()
	{
		if (Random.Range(0f, 1f) < 0.1f)
		{
			untilSwitch = Random.Range(5f, 20f);
		}
		else
		{
			untilSwitch = Random.Range(1f, 5f);
		}
	}

	private void Update()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		if (!PhotonNetwork.InRoom)
		{
			return;
		}
		if (!hasChecked)
		{
			if (PhotonNetwork.IsMasterClient && ((Component)this).transform.GetSiblingIndex() == 0)
			{
				ToggleLookers();
			}
			hasChecked = true;
		}
		Transform transform = ((Component)MainCamera.instance).transform;
		pivot.LookAt(transform.position);
		if (neverReturn)
		{
			selfDestructCounter -= Time.deltaTime;
			if (selfDestructCounter <= 0f)
			{
				Object.Destroy((Object)(object)((Component)pivot).gameObject);
				Object.Destroy((Object)(object)this);
			}
			return;
		}
		untilSwitch -= Time.deltaTime;
		float num = Vector3.Distance(transform.position, pivot.position);
		Vector3 forward = transform.forward;
		Vector3 val = pivot.position - transform.position;
		bool flag = Vector3.Dot(forward, val.normalized) > 0.8f && num < 40f;
		if (isActive & flag)
		{
			untilSwitch -= Time.deltaTime * 5f;
			hasLookedAtMeFor += Time.deltaTime;
		}
		bool flag2 = hasLookedAtMeFor > 3f;
		bool flag3 = num < 5f;
		if (view.IsMine && untilSwitch <= 0f)
		{
			isActive = !isActive;
			view.RPC("RPCA_Switch", (RpcTarget)0, new object[1] { isActive });
		}
		if (flag2 | flag3)
		{
			view.RPC("RPCA_CodeRed", (RpcTarget)3, Array.Empty<object>());
		}
	}

	[PunRPC]
	private void RPCA_Switch(bool switchTo)
	{
		if (!neverReturn)
		{
			anim.SetBool("IsActive", switchTo);
			SetRandomSwitch();
		}
	}

	[PunRPC]
	private void RPCA_CodeRed()
	{
		anim.SetBool("IsActive", false);
		neverReturn = true;
	}
}
