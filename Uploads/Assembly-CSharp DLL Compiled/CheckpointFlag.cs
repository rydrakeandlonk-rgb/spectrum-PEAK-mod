using System;
using System.Collections.Generic;
using Photon.Pun;
using UnityEngine;

public class CheckpointFlag : MonoBehaviour
{
	private static readonly int FlagColorPropertyId = Shader.PropertyToID("_BaseColor");

	private PhotonView _networkView;

	public float[] currentStatuses;

	public int currentPetrify;

	public List<ushort> stuckThornIndices = new List<ushort>();

	[HideInInspector]
	public Character planterCharacter;

	public Renderer flagRenderer;

	public Animator anim;

	public void Initialize(Character flagPlanterCharacter)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		planterCharacter = flagPlanterCharacter;
		currentStatuses = new float[Enum.GetNames(typeof(CharacterAfflictions.STATUSTYPE)).Length];
		Array.Copy(flagPlanterCharacter.refs.afflictions.currentStatuses, currentStatuses, flagPlanterCharacter.refs.afflictions.currentStatuses.Length);
		currentPetrify = flagPlanterCharacter.data.petrifyAmount;
		stuckThornIndices = new List<ushort>(flagPlanterCharacter.refs.afflictions.thornData.stuckThornIndices);
		planterCharacter.data.checkpointFlags.Add(this);
		((Component)this).transform.rotation = Quaternion.identity;
		((MonoBehaviour)this).Invoke("DisableAnim", 1f);
		if (((Component)this).TryGetComponent<PhotonView>(ref _networkView))
		{
			_networkView.RPC("SetColor", (RpcTarget)3, new object[1] { planterCharacter.refs.customization.PlayerColorAsVector });
		}
	}

	private void DisableAnim()
	{
		((Behaviour)anim).enabled = false;
	}

	[PunRPC]
	public void SetColor(Vector3 c)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		MaterialPropertyBlock val = new MaterialPropertyBlock();
		val.SetColor(FlagColorPropertyId, new Color(c.x, c.y, c.z));
		flagRenderer.SetPropertyBlock(val);
	}

	public void DestroySelf()
	{
		PhotonNetwork.Destroy(((Component)this).gameObject);
	}

	private void OnDisable()
	{
		if ((Object)(object)planterCharacter != (Object)null)
		{
			planterCharacter.data.checkpointFlags.Remove(this);
		}
	}

	private Color MaxSatVal(Color input)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		float num = default;
		float num2 = default;
		float num3 = default;
		Color.RGBToHSV(input, ref num, ref num2, ref num3);
		num2 = 1f;
		num3 = 1f;
		return Color.HSVToRGB(num, num2, num3);
	}
}
