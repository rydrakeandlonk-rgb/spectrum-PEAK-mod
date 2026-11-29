using Photon.Pun;
using UnityEngine;

namespace Peak;

public class PetrifiedScout : MonoBehaviourPunCallbacks
{
	[SerializeField]
	private Character spawnedFromCharacter;

	public Transform hip;

	private PlayerCustomizationDummy customization;

	public Transform daggerTransform;

	private PhysicsSyncer syncer;

	public float minBreakVelocity;

	public GameObject[] brokenBodyPieces;

	public GameObject normalBody;

	public SFX_Instance breakSFX;

	public void Awake()
	{
		customization = ((Component)this).GetComponent<PlayerCustomizationDummy>();
		syncer = ((Component)this).GetComponent<PhysicsSyncer>();
	}

	[PunRPC]
	public void RPC_BreakPetrifiedScout()
	{
		Break();
	}

	public void Break()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		normalBody.SetActive(false);
		breakSFX.Play(normalBody.transform.position);
		for (int i = 0; i < brokenBodyPieces.Length; i++)
		{
			brokenBodyPieces[i].transform.SetParent((Transform)null);
			brokenBodyPieces[i].SetActive(true);
			Object.Destroy((Object)(object)brokenBodyPieces[i].gameObject, 10f + Random.value);
		}
	}

	[PunRPC]
	public void RPC_SpawnPetrifiedScout(int characterID, bool killedByDagger)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (!Character.GetCharacterWithPhotonID(characterID, out var characterResult))
		{
			return;
		}
		spawnedFromCharacter = characterResult;
		Bodypart[] componentsInChildren = ((Component)((Component)this).transform).GetComponentsInChildren<Bodypart>();
		foreach (Bodypart bodypart in componentsInChildren)
		{
			Bodypart bodypart2 = characterResult.GetBodypart(bodypart.partType);
			_ = bodypart.partType;
			if (!((Object)(object)bodypart2 == (Object)null))
			{
				bodypart.transform.position = bodypart2.transform.position;
				bodypart.transform.rotation = bodypart2.transform.rotation;
			}
		}
		customization.UpdateDummy(((MonoBehaviourPun)characterResult).photonView.Owner);
		customization.DesaturateFace();
		if (Object.op_Implicit((Object)(object)customization.refs) && Object.op_Implicit((Object)(object)customization.refs.medalRenderer))
		{
			customization.refs.medalRenderer.enabled = false;
		}
		((Component)daggerTransform).gameObject.SetActive(killedByDagger);
		if (Object.op_Implicit((Object)(object)syncer) && !((MonoBehaviourPun)this).photonView.IsMine)
		{
			syncer.ResetRecievedData();
		}
	}
}
