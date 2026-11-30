using System;
using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class ScoutCannon : MonoBehaviour
{
	public float launchForce = 500f;

	public float itemLaunchForce = 500f;

	public float backpackLaunchForce = 5000f;

	public float fallFor = 1f;

	public float pullForce = 10f;

	public float pushForce = 10f;

	public bool lit;

	public float fireTime = 3f;

	public ParticleSystem litParticle;

	public ParticleSystem fireParticle;

	public GameObject fireSFX;

	public Animator anim;

	private MaterialPropertyBlock mpb;

	private PhotonView view;

	private Transform tube;

	private Transform entry;

	private Character target;

	private int targetID = -1;

	private List<Character> characters = new List<Character>();

	private MeshRenderer[] _mr;

	public bool holdOnFinish => false;

	private MeshRenderer[] meshRenderers
	{
		get
		{
			if (_mr == null)
			{
				_mr = ((Component)tube).GetComponentsInChildren<MeshRenderer>();
			}
			return _mr;
		}
		set
		{
			_mr = value;
		}
	}

	private void FixedUpdate()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		if (!PhotonNetwork.IsMasterClient)
		{
			return;
		}
		float num = 1f;
		float num2 = num;
		Character character = null;
		characters.Clear();
		characters.AddRange(Character.AllCharacters);
		characters.AddRange(Character.AllBotCharacters);
		foreach (Character character2 in characters)
		{
			float num3 = Vector3.Distance(character2.Center, entry.position);
			if (num3 < num2)
			{
				num2 = num3;
				character = character2;
			}
			if (!(num3 < num))
			{
				continue;
			}
			RaycastHit val3;
			if ((Object)(object)character2 == (Object)(object)target)
			{
				if (character2.data.sinceJump < 0.5f)
				{
					continue;
				}
				List<Bodypart> partList = character2.refs.ragdoll.partList;
				if (character2.isBot && character2.data.fallSeconds == 0f)
				{
					character2.Fall(2f);
				}
				foreach (Bodypart item in partList)
				{
					BodypartType partType = item.partType;
					if (partType == BodypartType.Hand_L || partType == BodypartType.Hand_R || partType == BodypartType.Elbow_L || partType == BodypartType.Elbow_R || partType == BodypartType.Arm_L || partType == BodypartType.Arm_R)
					{
						continue;
					}
					Vector3 val = item.transform.position - tube.position;
					val = Vector3.Project(val, tube.forward);
					Vector3 val2 = tube.position + val - item.transform.position;
					val2 = Vector3.ClampMagnitude(val2, 1f);
					item.Rig.AddForce(val2 * pullForce, (ForceMode)5);
					if (entry.InverseTransformPoint(item.transform.position).z < 0f)
					{
						val3 = HelperFunctions.LineCheck(entry.position, item.transform.position, HelperFunctions.LayerType.Map, 0f, (QueryTriggerInteraction)1);
						if (Object.op_Implicit((Object)(object)val3.transform))
						{
							val2 = entry.forward;
							item.Rig.AddForce(val2 * pullForce, (ForceMode)5);
						}
					}
				}
			}
			else
			{
				val3 = HelperFunctions.LineCheck(tube.position, character2.Center, HelperFunctions.LayerType.Map, 0f, (QueryTriggerInteraction)1);
				if ((Object)(object)val3.transform == (Object)null)
				{
					Vector3 val4 = tube.position - character2.Center;
					val4.Normalize();
					character2.AddForce(-val4 * pushForce);
				}
			}
		}
		if ((Object)(object)target != (Object)(object)character)
		{
			if ((Object)(object)character == (Object)null)
			{
				view.RPC("RPCA_SetTarget", (RpcTarget)0, new object[1] { -1 });
			}
			else
			{
				view.RPC("RPCA_SetTarget", (RpcTarget)0, new object[1] { character.refs.view.ViewID });
			}
		}
	}

	[PunRPC]
	private void RPCA_SetTarget(int setTargetID)
	{
		targetID = setTargetID;
		if (targetID == -1)
		{
			target = null;
		}
		else
		{
			target = ((Component)PhotonNetwork.GetPhotonView(targetID)).GetComponent<Character>();
		}
	}

	private void Awake()
	{
		tube = ((Component)this).transform.Find("Cannon");
		entry = tube.Find("Entry");
		view = ((Component)this).GetComponent<PhotonView>();
	}

	public void CancelCast(Character interactor)
	{
	}

	public void Light()
	{
		view.RPC("RPCA_Light", (RpcTarget)0, Array.Empty<object>());
	}

	[PunRPC]
	public void RPCA_Light()
	{
		((MonoBehaviour)this).StartCoroutine(LightRoutine());
		IEnumerator LightRoutine()
		{
			lit = true;
			litParticle.Play();
			anim.Play("Light");
			yield return (object)new WaitForSeconds(fireTime);
			anim.Play("Fire");
			fireParticle.Play();
			fireSFX.SetActive(true);
			if (view.IsMine)
			{
				FireTargets();
			}
			yield return (object)new WaitForSeconds(fallFor);
			lit = false;
		}
	}

	private void FireTargets()
	{
		LaunchPlayers();
		LaunchItems();
	}

	private void LaunchPlayers()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		List<Character> list = new List<Character>();
		if (Object.op_Implicit((Object)(object)target))
		{
			list.Add(target);
		}
		foreach (Character allCharacter in Character.AllCharacters)
		{
			if (!(Vector3.Distance(allCharacter.Center, entry.position) > 0.75f) && !((Object)(object)allCharacter == (Object)(object)target))
			{
				list.Add(allCharacter);
			}
		}
		foreach (Character allBotCharacter in Character.AllBotCharacters)
		{
			if (!(Vector3.Distance(allBotCharacter.Center, entry.position) > 0.75f) && !((Object)(object)allBotCharacter == (Object)(object)target))
			{
				list.Add(allBotCharacter);
			}
		}
		foreach (Character item in list)
		{
			view.RPC("RPCA_LaunchTarget", (RpcTarget)0, new object[1] { item.refs.view.ViewID });
		}
	}

	private void LaunchItems()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		Collider[] array = Physics.OverlapSphere(tube.position, 1f, LayerMask.op_Implicit(HelperFunctions.GetMask(HelperFunctions.LayerType.AllPhysical)));
		List<Item> list = new List<Item>();
		Collider[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			Item componentInParent = ((Component)array2[i]).GetComponentInParent<Item>();
			if (Object.op_Implicit((Object)(object)componentInParent) && componentInParent.itemState == ItemState.Ground)
			{
				RaycastHit val = HelperFunctions.LineCheck(tube.position, componentInParent.Center(), HelperFunctions.LayerType.Map, 0f, (QueryTriggerInteraction)1);
				if (!Object.op_Implicit((Object)(object)val.transform) && !list.Contains(componentInParent))
				{
					list.Add(componentInParent);
				}
			}
		}
		foreach (Item item in list)
		{
			view.RPC("RPCA_LaunchItem", (RpcTarget)0, new object[1] { ((MonoBehaviourPun)item).photonView.ViewID });
		}
	}

	[PunRPC]
	public void RPCA_LaunchItem(int targetID)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		PhotonView photonView = PhotonNetwork.GetPhotonView(targetID);
		if ((Object)(object)photonView == (Object)null)
		{
			return;
		}
		Item component = ((Component)photonView).GetComponent<Item>();
		if (!((Object)(object)component == (Object)null))
		{
			component.lastThrownTime = Time.time;
			GlobalEvents.TriggerItemThrown(component);
			if (component is Backpack)
			{
				component.rig.AddForce(tube.forward * backpackLaunchForce, (ForceMode)2);
			}
			else
			{
				component.rig.AddForce(tube.forward * itemLaunchForce, (ForceMode)2);
			}
		}
	}

	[PunRPC]
	public void RPCA_LaunchTarget(int targetID)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		PhotonView photonView = PhotonNetwork.GetPhotonView(targetID);
		if ((Object)(object)photonView == (Object)null)
		{
			return;
		}
		Character t = ((Component)photonView).GetComponent<Character>();
		if (!((Object)(object)t == (Object)null))
		{
			if (t.IsLocal)
			{
				t.data.launchedByCannon = true;
			}
			t.RPCA_Fall(fallFor, 0f);
			t.AddForce(tube.forward * launchForce);
			((MonoBehaviour)this).StartCoroutine(ILaunch());
		}
		IEnumerator ILaunch()
		{
			float c = 0f;
			while (c < fallFor)
			{
				c += Time.deltaTime;
				if (Object.op_Implicit((Object)(object)t))
				{
					t.ClampSinceGrounded(1f);
				}
				yield return null;
			}
			if (Object.op_Implicit((Object)(object)t))
			{
				t.data.fallSeconds = 0f;
			}
			c = 0f;
			while (c < 4f)
			{
				c += Time.deltaTime;
				if (Object.op_Implicit((Object)(object)t))
				{
					t.ClampSinceGrounded(1f);
				}
				yield return null;
			}
			t.data.launchedByCannon = false;
		}
	}
}
