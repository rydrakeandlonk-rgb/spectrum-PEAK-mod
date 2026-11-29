using Photon.Pun;
using UnityEngine;

public class BananaPeel : MonoBehaviour
{
	private float counter = 2.5f;

	private Item item;

	public SFX_Instance[] slipSFX;

	private void Start()
	{
		item = ((Component)this).GetComponent<Item>();
	}

	private void Update()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (item.itemState == ItemState.Ground)
		{
			counter += Time.deltaTime;
			if (!(counter < 3f) && !(Vector3.Distance(Character.localCharacter.Center, ((Component)this).transform.position) > 1f) && Character.localCharacter.data.isGrounded && !(Character.localCharacter.data.avarageVelocity.magnitude < 1.5f))
			{
				counter = 0f;
				((Component)this).GetComponent<PhotonView>().RPC("RPCA_TriggerBanana", (RpcTarget)0, new object[1] { Character.localCharacter.refs.view.ViewID });
			}
		}
	}

	[PunRPC]
	public void RPCA_TriggerBanana(int viewID)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		Character component = ((Component)PhotonView.Find(viewID)).GetComponent<Character>();
		if (!((Object)(object)component == (Object)null))
		{
			((Component)this).GetComponent<Rigidbody>().AddForce((component.data.lookDirection_Flat * 0.5f + Vector3.up) * 40f, (ForceMode)1);
			Rigidbody bodypartRig = component.GetBodypartRig(BodypartType.Foot_R);
			Rigidbody bodypartRig2 = component.GetBodypartRig(BodypartType.Foot_L);
			Rigidbody bodypartRig3 = component.GetBodypartRig(BodypartType.Hip);
			Rigidbody bodypartRig4 = component.GetBodypartRig(BodypartType.Head);
			component.RPCA_Fall(2f, 0f);
			bodypartRig.AddForce((component.data.lookDirection_Flat + Vector3.up) * 200f, (ForceMode)1);
			bodypartRig2.AddForce((component.data.lookDirection_Flat + Vector3.up) * 200f, (ForceMode)1);
			bodypartRig3.AddForce(Vector3.up * 1500f, (ForceMode)1);
			bodypartRig4.AddForce(component.data.lookDirection_Flat * -300f, (ForceMode)1);
			for (int i = 0; i < slipSFX.Length; i++)
			{
				slipSFX[i].Play(((Component)this).transform.position);
			}
		}
	}
}
