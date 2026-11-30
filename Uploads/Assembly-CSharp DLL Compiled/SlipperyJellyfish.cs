using Photon.Pun;
using UnityEngine;

public class SlipperyJellyfish : MonoBehaviour
{
	private TriggerRelay relay;

	public SFX_Instance[] slipSFX;

	private float lastSlipped;

	private float timeSinceLastSlipped => Time.time - lastSlipped;

	private void Start()
	{
		relay = ((Component)this).GetComponentInParent<TriggerRelay>();
		lastSlipped = Time.time;
	}

	public void OnTriggerEnter(Collider other)
	{
		if (!(timeSinceLastSlipped < 3f) && CharacterRagdoll.TryGetCharacterFromCollider(other, out var character) && character.IsLocal)
		{
			lastSlipped = Time.time;
			relay.view.RPC("RPCA_TriggerWithTarget", (RpcTarget)0, new object[2]
			{
				((Component)this).transform.GetSiblingIndex(),
				Character.localCharacter.refs.view.ViewID
			});
		}
	}

	public void Trigger(int targetID)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		Character component = ((Component)PhotonView.Find(targetID)).GetComponent<Character>();
		if (!((Object)(object)component == (Object)null))
		{
			Rigidbody bodypartRig = component.GetBodypartRig(BodypartType.Foot_R);
			Rigidbody bodypartRig2 = component.GetBodypartRig(BodypartType.Foot_L);
			Rigidbody bodypartRig3 = component.GetBodypartRig(BodypartType.Hip);
			Rigidbody bodypartRig4 = component.GetBodypartRig(BodypartType.Head);
			component.RPCA_Fall(2f, 0f);
			bodypartRig.AddForce((component.data.lookDirection_Flat + Vector3.up) * 200f, (ForceMode)1);
			bodypartRig2.AddForce((component.data.lookDirection_Flat + Vector3.up) * 200f, (ForceMode)1);
			bodypartRig3.AddForce(Vector3.up * 1500f, (ForceMode)1);
			bodypartRig4.AddForce(component.data.lookDirection_Flat * -300f, (ForceMode)1);
			component.refs.afflictions.AddStatus(CharacterAfflictions.STATUSTYPE.Poison, 0.05f, fromRPC: true);
			for (int i = 0; i < slipSFX.Length; i++)
			{
				slipSFX[i].Play(((Component)this).transform.position);
			}
		}
	}
}
