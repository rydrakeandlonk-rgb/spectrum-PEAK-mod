using System;
using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class Tornado : MonoBehaviour
{
	public Animator tornadoSFX;

	public float force;

	public float range = 25f;

	public float captureDistance = 10f;

	public AnimationCurve inStrC;

	public AnimationCurve upStrC;

	private PhotonView view;

	private float lifeTime;

	private bool dying;

	private Vector3 tornadoPos;

	public float tornadoLifetimeMin = 30f;

	public float tornadoLifetimeMax = 120f;

	private Transform targetParent;

	public Transform target;

	private float syncCounter;

	private float selectNewTargetInSeconds;

	private Vector3 vel;

	private List<Character> ignoredCharacters = new List<Character>();

	private List<Character> caughtCharacters = new List<Character>();

	private float counter;

	private void Start()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		view = ((Component)this).GetComponent<PhotonView>();
		((Component)this).transform.localScale = Vector3.zero;
		lifeTime = Random.Range(tornadoLifetimeMin, tornadoLifetimeMax);
		tornadoPos = ((Component)this).transform.position;
	}

	private void OnDrawGizmosSelected()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.cyan;
		Gizmos.DrawWireSphere(((Component)this).transform.position, range);
		Gizmos.color = Color.red;
		Gizmos.DrawWireSphere(((Component)this).transform.position, captureDistance);
	}

	private void Update()
	{
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (view.IsMine)
		{
			syncCounter += Time.deltaTime;
			if (syncCounter > 0.5f)
			{
				syncCounter = 0f;
				view.RPC("RPCA_SyncTornado", (RpcTarget)0, new object[1] { vel });
			}
		}
		if (!dying)
		{
			((Component)this).transform.localScale = Vector3.Lerp(((Component)this).transform.localScale, Vector3.one, Time.deltaTime * 0.25f);
			lifeTime -= Time.deltaTime;
			if (lifeTime < 0f && view.IsMine)
			{
				view.RPC("RPCA_TornadoDie", (RpcTarget)0, Array.Empty<object>());
			}
		}
		else
		{
			((Component)this).transform.localScale = Vector3.MoveTowards(((Component)this).transform.localScale, Vector3.zero, Time.deltaTime * 0.2f);
			tornadoSFX.SetBool("Die", true);
			if (((Component)this).transform.localScale.x < 0.01f && view.IsMine)
			{
				PhotonNetwork.Destroy(((Component)this).gameObject);
			}
		}
		if (view.IsMine)
		{
			TargetSelection();
		}
		Movement();
	}

	[PunRPC]
	private void RPCA_SyncTornado(Vector3 syncVel)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		vel = syncVel;
	}

	[PunRPC]
	private void RPCA_TornadoDie()
	{
		dying = true;
	}

	private void TargetSelection()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		selectNewTargetInSeconds -= Time.deltaTime;
		if (!Object.op_Implicit((Object)(object)target) || selectNewTargetInSeconds < 0f || (Object.op_Implicit((Object)(object)target) && HelperFunctions.FlatDistance(((Component)this).transform.position, target.position) < 10f))
		{
			selectNewTargetInSeconds = Random.Range(5f, 30f);
			PickTarget();
		}
	}

	private void PickTarget()
	{
		view.RPC("RPCA_SelectTargetPos", (RpcTarget)0, new object[1] { Random.Range(0, targetParent.childCount) });
	}

	[PunRPC]
	public void RPCA_SelectTargetPos(int targetID)
	{
		target = targetParent.GetChild(targetID);
	}

	private void Movement()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)target == (Object)null))
		{
			Vector3 val = vel;
			Vector3 val2 = (target.position - tornadoPos).Flat();
			vel = FRILerp.Lerp(val, val2.normalized * 15f, 0.15f);
			tornadoPos += vel * Time.deltaTime;
			RaycastHit groundPosRaycast = HelperFunctions.GetGroundPosRaycast(tornadoPos + Vector3.up * 200f, HelperFunctions.LayerType.Terrain);
			if (Object.op_Implicit((Object)(object)groundPosRaycast.transform) && Vector3.Distance(tornadoPos, groundPosRaycast.point) < 100f)
			{
				((Component)this).transform.position = groundPosRaycast.point;
			}
			else
			{
				((Component)this).transform.position = tornadoPos;
			}
		}
	}

	private void FixedUpdate()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (((Component)this).transform.localScale.x < 0.1f)
		{
			if (caughtCharacters.Count > 0)
			{
				caughtCharacters.Clear();
			}
			if (ignoredCharacters.Count > 0)
			{
				ignoredCharacters.Clear();
			}
		}
		else
		{
			AttractCharacters();
			CapturedCharacter();
			Feedback();
		}
	}

	private void CapturedCharacter()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		if (caughtCharacters.Count == 0)
		{
			return;
		}
		foreach (Character item in new List<Character>(caughtCharacters))
		{
			if (!ignoredCharacters.Contains(item) && !((Object)(object)item == (Object)null))
			{
				float num = 15f;
				Vector3 val = (item.Center - ((Component)this).transform.position).Flat();
				Vector3 val2 = val.normalized * num;
				Vector3 val3 = ((Component)this).transform.position + val2;
				float y = HelperFunctions.GetGroundPos(val3, HelperFunctions.LayerType.Terrain).y;
				if (y > val3.y)
				{
					val3.y = y;
				}
				Vector3 val4 = (val3 - item.Center).Flat();
				val = Vector3.Cross(Vector3.up, val2);
				Vector3 normalized = val.normalized;
				item.AddForce(normalized * force);
				item.AddForce(val4 * force * 0.2f);
				item.AddForce(Vector3.up * (19f + Mathf.Abs(Height(item) * 1f)));
				item.ClampSinceGrounded(0.5f);
				if (item.IsLocal)
				{
					item.GetBodypartRig(BodypartType.Torso).AddTorque(Vector3.up * 200f, (ForceMode)5);
					item.GetBodypartRig(BodypartType.Hip).AddTorque(Vector3.up * 200f, (ForceMode)5);
					item.GetBodypartRig(BodypartType.Torso).AddTorque(val2.normalized * 100f, (ForceMode)5);
					item.GetBodypartRig(BodypartType.Hip).AddTorque(val2.normalized * 100f, (ForceMode)5);
				}
				else
				{
					item.GetBodypartRig(BodypartType.Torso).AddTorque(Vector3.up * 500f, (ForceMode)5);
					item.GetBodypartRig(BodypartType.Hip).AddTorque(Vector3.up * 500f, (ForceMode)5);
					item.GetBodypartRig(BodypartType.Torso).AddTorque(val2.normalized * 500f, (ForceMode)5);
					item.GetBodypartRig(BodypartType.Hip).AddTorque(val2.normalized * 500f, (ForceMode)5);
				}
				item.refs.movement.ApplyExtraDrag(0.95f, ignoreRagdoll: true);
				item.RPCA_Fall(0.5f, 0f);
				if (item.IsLocal && LetTargetGo(item, val3))
				{
					view.RPC("RPCA_ThrowPlayer", (RpcTarget)0, new object[1] { item.refs.view.ViewID });
				}
			}
		}
	}

	private bool LetTargetGo(Character target, Vector3 orbitSpot)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (Height(target) > 50f && target.data.avarageVelocity.x > 0f != target.Center.x > 0f)
		{
			return true;
		}
		if (Vector3.Distance(orbitSpot, target.Center) > 30f)
		{
			return true;
		}
		if (target.IsStuck())
		{
			return true;
		}
		return false;
	}

	private float Height(Character target)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		return target.Center.y - ((Component)this).transform.position.y;
	}

	[PunRPC]
	private void RPCA_ThrowPlayer(int targetView)
	{
		Character target = ((Component)PhotonView.Find(targetView)).GetComponent<Character>();
		if (caughtCharacters.Contains(target))
		{
			caughtCharacters.Remove(target);
		}
		((MonoBehaviour)this).StartCoroutine(IIgnoreChar());
		IEnumerator IIgnoreChar()
		{
			ignoredCharacters.Add(target);
			float c = 0f;
			while (c < 3f)
			{
				target.ClampSinceGrounded(2f);
				c += Time.fixedDeltaTime;
				yield return (object)new WaitForFixedUpdate();
			}
			yield return (object)new WaitForSeconds(2f);
			if (Object.op_Implicit((Object)(object)target) && ignoredCharacters.Contains(target))
			{
				ignoredCharacters.Remove(target);
			}
		}
	}

	private void Feedback()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		counter += Time.deltaTime;
		if (counter > 0.2f)
		{
			GamefeelHandler.instance.AddPerlinShakeProximity(((Component)this).transform.position, 3f, 0.4f, 15f, range * 1f);
			counter = 0f;
		}
	}

	private void AttractCharacters()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		float num = ((Component)this).transform.localScale.x * range;
		float num2 = ((Component)this).transform.localScale.x * captureDistance;
		foreach (Character allCharacter in Character.AllCharacters)
		{
			if (ignoredCharacters.Contains(allCharacter) || caughtCharacters.Contains(allCharacter))
			{
				continue;
			}
			float num3 = HelperFunctions.FlatDistance(((Component)this).transform.position, allCharacter.Center);
			if (!(num3 > num) && !(Height(allCharacter) < -10f) && !(Height(allCharacter) > 50f))
			{
				float num4 = Mathf.Clamp01(1f - num3 / num);
				float num5 = inStrC.Evaluate(num4);
				float num6 = upStrC.Evaluate(num4);
				Vector3 val = (((Component)this).transform.position - allCharacter.Center).Flat();
				Vector3 normalized = val.normalized;
				float num7 = 1f;
				if (allCharacter.data.isCrouching)
				{
					num7 = 0.25f;
				}
				allCharacter.AddForce(normalized * force * num5 * 1.2f * num7 + Vector3.up * force * num6 * num7, 0.8f);
				if (num3 < num2 && allCharacter.IsLocal && !allCharacter.IsStuck())
				{
					view.RPC("RPCA_CaptureCharacter", (RpcTarget)0, new object[1] { allCharacter.refs.view.ViewID });
				}
			}
		}
	}

	[PunRPC]
	private void RPCA_CaptureCharacter(int targetViewID)
	{
		Character component = ((Component)PhotonView.Find(targetViewID)).GetComponent<Character>();
		caughtCharacters.Add(component);
	}

	[PunRPC]
	internal void RPCA_InitTornado(int targetViewID)
	{
		view = ((Component)this).GetComponent<PhotonView>();
		targetParent = ((Component)PhotonView.Find(targetViewID)).transform.Find("TornadoPoints");
	}
}
