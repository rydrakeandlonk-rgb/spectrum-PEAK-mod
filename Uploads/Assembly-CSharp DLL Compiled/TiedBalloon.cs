using System.Collections;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class TiedBalloon : MonoBehaviourPunCallbacks
{
	public LineRenderer lr;

	public Transform anchor;

	public Transform start;

	public Transform end;

	public Rigidbody rb;

	public MeshRenderer balloonRenderer;

	public float floatForce = 10f;

	public int colorIndex;

	private float initialHeight;

	public float popHeight = 100f;

	public float popTime = 10f;

	private CharacterBalloons characterBalloons;

	private float initialTime;

	private Vector3[] positions = new Vector3[2];

	public void Init(CharacterBalloons characterBalloons, float height, int colorID)
	{
		((MonoBehaviourPun)this).photonView.RPC("RPC_Init", (RpcTarget)0, new object[3]
		{
			((MonoBehaviourPun)characterBalloons).photonView.ViewID,
			height,
			colorID
		});
	}

	public override void OnPlayerEnteredRoom(Player newPlayer)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (((MonoBehaviourPun)this).photonView.IsMine)
		{
			((MonoBehaviourPun)this).photonView.RPC("RPC_Init", newPlayer, new object[3]
			{
				((MonoBehaviourPun)characterBalloons).photonView.ViewID,
				characterBalloons.character.Center.y,
				colorIndex
			});
		}
	}

	[PunRPC]
	public void RPC_Init(int characterID, float height, int colorID)
	{
		((MonoBehaviour)this).StartCoroutine(InitRoutine(characterID, height, colorID));
	}

	private IEnumerator InitRoutine(int characterID, float height, int colorID)
	{
		while (!Object.op_Implicit((Object)(object)Character.localCharacter))
		{
			yield return null;
		}
		PhotonView val = PhotonView.Find(characterID);
		if (!((Object)(object)val == (Object)null))
		{
			CharacterBalloons component = ((Component)val).GetComponent<CharacterBalloons>();
			((Renderer)balloonRenderer).material = Character.localCharacter.refs.balloons.balloonColors[colorID];
			colorIndex = colorID;
			initialHeight = height;
			initialTime = Time.time;
			characterBalloons = component;
			component.tiedBalloons.Add(this);
		}
	}

	private void LateUpdate()
	{
		UpdateLineRenderer();
	}

	private void FixedUpdate()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		rb.AddForce(Vector3.up * floatForce, (ForceMode)5);
		UpdateLineRenderer();
		if (((MonoBehaviourPun)this).photonView.IsMine && (((Component)rb).transform.position.y > initialHeight + popHeight || Time.time > initialTime + popTime))
		{
			Pop();
		}
	}

	public void Pop()
	{
		if (((MonoBehaviourPun)this).photonView.IsMine)
		{
			PhotonNetwork.Destroy(((Component)this).gameObject);
		}
	}

	private void OnDestroy()
	{
		characterBalloons.RemoveBalloon(this);
	}

	private void UpdateLineRenderer()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		positions[0] = start.position;
		positions[1] = end.position;
		lr.SetPositions(positions);
	}
}
