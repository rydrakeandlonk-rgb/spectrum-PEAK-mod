using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Peak.Network;
using Photon.Pun;
using UnityEngine;

namespace Peak;

public class ScoutmasterGhostOrbiter : MonoBehaviour
{
	public GameObject soul;

	private Character orbitCharacter;

	public PhotonView view;

	private void Start()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		soul.transform.localScale = Vector3.zero;
		TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOScale(soul.transform, Vector3.one, 1f), (Ease)27);
	}

	private void Update()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		bool flag = (Object)(object)orbitCharacter != (Object)null;
		if (flag)
		{
			((Component)this).transform.position = Vector3.Lerp(((Component)this).transform.position, orbitCharacter.VirtualCenter, Time.deltaTime * 8f);
		}
		if (NetCode.Session.IsHost && (!flag || orbitCharacter.data.dead))
		{
			PickOrbitCharacter();
		}
	}

	private void PickOrbitCharacter()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		float num = -10000f;
		Character character = null;
		foreach (Character allCharacter in Character.AllCharacters)
		{
			if (!allCharacter.data.dead && allCharacter.Center.y > num)
			{
				character = allCharacter;
				num = allCharacter.Center.y;
			}
		}
		SetOrbitCharacter(character);
	}

	public void SetOrbitCharacter(Character character)
	{
		if (Object.op_Implicit((Object)(object)character))
		{
			view.RPC("RPC_SetOrbitCharacter", (RpcTarget)3, new object[1] { ((MonoBehaviourPun)character).photonView });
		}
	}

	[PunRPC]
	public void RPC_SetOrbitCharacter(PhotonView characterView)
	{
		Character component = ((Component)characterView).GetComponent<Character>();
		orbitCharacter = component;
	}
}
