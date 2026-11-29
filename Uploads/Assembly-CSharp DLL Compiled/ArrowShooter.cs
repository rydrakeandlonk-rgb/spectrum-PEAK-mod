using System.Collections;
using Photon.Pun;
using UnityEngine;
using Zorro.Core;

public class ArrowShooter : MonoBehaviourPunCallbacks, IPunObservable
{
	public float range;

	public GameObject arrowPrefab;

	private int _ammo = 3;

	private PhotonView view;

	public float reloadTime;

	private bool reloading;

	public Transform shooter;

	private Vector3 pos;

	private Vector3 forward;

	private Vector3 targetLastPosition;

	private float moveAcumulator;

	public ParticleSystem trailParticles;

	public ParticleSystem firedParticles;

	public ParticleSystem emptyParticles;

	public SFX_Instance[] shotSFX;

	public float knockback;

	public LineRenderer lineRenderer;

	public Material colorblindLineMaterial;

	private int defaultLayer;

	private int characterLayer;

	private bool initialized;

	private int dummyArrows = 1;

	public int ammo
	{
		get
		{
			return _ammo;
		}
		set
		{
			_ammo = value;
			UpdateLine();
		}
	}

	public bool empty => ammo <= 0;

	private void Awake()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		view = ((Component)this).GetComponent<PhotonView>();
		dummyArrows = Random.Range(1, 3);
		SpawnWarningArrows(dummyArrows);
		defaultLayer = LayerMask.NameToLayer("Default");
		characterLayer = LayerMask.NameToLayer("Character");
		pos = ((Component)shooter).transform.position;
		forward = shooter.forward;
		DrawWarningLine();
	}

	public override void OnEnable()
	{
		SetColorblind();
		((MonoBehaviourPunCallbacks)this).OnEnable();
	}

	private void SetColorblind()
	{
		if (Object.op_Implicit((Object)(object)GUIManager.instance) && GUIManager.instance.colorblindness)
		{
			((Renderer)lineRenderer).material = colorblindLineMaterial;
		}
	}

	public void DrawWarningLine()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		lineRenderer.SetPosition(0, Vector3.zero);
		RaycastHit val = default;
		if (Physics.Raycast(pos, forward, ref val, range, LayerMask.op_Implicit(HelperFunctions.terrainMapMask), (QueryTriggerInteraction)1))
		{
			Vector3 val2 = ((Component)lineRenderer).transform.InverseTransformPoint(val.point);
			lineRenderer.SetPosition(1, val2);
		}
		else
		{
			lineRenderer.SetPosition(1, -Vector3.forward * range * 2f);
		}
	}

	private void FixedUpdate()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		RaycastHit val = default;
		if (empty || reloading || !Physics.Raycast(pos, forward, ref val, range, LayerMask.op_Implicit(HelperFunctions.AllPhysical), (QueryTriggerInteraction)1))
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		if (Object.op_Implicit((Object)(object)val.collider))
		{
			Character character;
			if (((Component)val.collider).gameObject.layer == defaultLayer && (Object)(object)val.rigidbody != (Object)null && !val.rigidbody.isKinematic)
			{
				flag2 = true;
				Physics.Raycast(pos, forward, ref val, range, LayerMask.op_Implicit(HelperFunctions.AllPhysicalExceptDefault), (QueryTriggerInteraction)1);
			}
			else if (((Component)val.collider).gameObject.layer == characterLayer && CharacterRagdoll.TryGetCharacterFromCollider(val.collider, out character) && ((MonoBehaviourPun)character).photonView.IsMine)
			{
				flag = true;
				view.RPC("FireArrowVisuals_RPC", (RpcTarget)0, new object[2] { val.point, true });
				character.refs.afflictions.AddArrow(val.point, -forward);
				character.AddForceAtPosition(forward * knockback, val.point, 400f);
				Singleton<AchievementManager>.Instance.LocalCharacterHitByTrap();
			}
		}
		if (flag2 && !flag && PhotonNetwork.IsMasterClient)
		{
			Vector3 val2 = (Object.op_Implicit((Object)(object)val.collider) ? val.point : (pos + forward * range));
			view.RPC("FireArrowVisuals_RPC", (RpcTarget)0, new object[2] { val2, false });
		}
	}

	private void UpdateLine()
	{
		((Renderer)lineRenderer).enabled = !empty;
	}

	[PunRPC]
	public void FireArrowVisuals_RPC(Vector3 targetPos, bool hitPlayer)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		firedParticles.Play();
		for (int i = 0; i < shotSFX.Length; i++)
		{
			shotSFX[i].Play(((Component)this).transform.position);
		}
		Vector3 val = targetPos - pos;
		Vector3 val2 = pos + val * 0.5f;
		ParticleSystem val3 = Object.Instantiate<ParticleSystem>(trailParticles, val2, Quaternion.identity);
		ShapeModule shape = val3.shape;
		shape.radius = Vector3.Distance(targetPos, ((Component)this).transform.position) / 2f;
		((Component)val3).transform.rotation = Quaternion.LookRotation(val, ((Component)this).transform.up);
		if (!hitPlayer)
		{
			SpawnWarningArrow();
		}
		ammo--;
		((MonoBehaviour)this).StartCoroutine(Reload());
		IEnumerator Reload()
		{
			moveAcumulator = 0f;
			reloading = true;
			yield return (object)new WaitForSeconds(reloadTime);
			reloading = false;
		}
	}

	public void SpawnWarningArrows(int count)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (!(Vector3.Dot(forward, Vector3.down) > 0.75f))
		{
			dummyArrows = count;
			DrawWarningLine();
			for (int i = 0; i < count; i++)
			{
				SpawnWarningArrow();
			}
		}
	}

	public void SpawnWarningArrow()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = ((Component)shooter).transform.up * Random.Range(-0.8f, 0.8f) + ((Component)shooter).transform.right * Random.Range(-0.8f, 0.8f);
		RaycastHit val2 = default;
		if (Physics.Raycast(pos + val, forward, ref val2, range, LayerMask.op_Implicit(HelperFunctions.terrainMapMask)))
		{
			GameObject val3 = Object.Instantiate<GameObject>(arrowPrefab, val2.point, Quaternion.identity);
			val3.transform.parent = ((Component)this).transform;
			val3.transform.forward = val2.point - pos;
			val3.transform.Rotate(new Vector3((float)Random.Range(-5, 5), (float)Random.Range(-5, 5), (float)Random.Range(-5, 5)));
		}
	}

	public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
		if (stream.IsWriting)
		{
			stream.SendNext((object)ammo);
		}
		else
		{
			ammo = (int)stream.ReceiveNext();
		}
	}
}
