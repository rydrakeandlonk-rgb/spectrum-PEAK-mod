using Photon.Pun;
using UnityEngine;

public class JetpackItem : ItemComponent, IPunObservable
{
	public float startingFuel = 100f;

	[SerializeField]
	private float fuel;

	public ParticleSystem fuelFlame;

	public SFX_Instance fuelFlameSFX;

	private void Start()
	{
		fuel = GetData(DataEntryKey.Fuel, SetupDefaultFuel).Value;
		item.SetUseRemainingPercentage(fuel / startingFuel);
	}

	public override void OnInstanceDataSet()
	{
		fuel = GetData(DataEntryKey.Fuel, SetupDefaultFuel).Value;
		item.SetUseRemainingPercentage(fuel / startingFuel);
	}

	private FloatItemData SetupDefaultFuel()
	{
		return new FloatItemData
		{
			Value = startingFuel
		};
	}

	public void AddFuel(float addedFuel)
	{
		((MonoBehaviourPun)this).photonView.RPC("RPCAddFuel", (RpcTarget)0, new object[1] { addedFuel });
	}

	[PunRPC]
	private void RPCAddFuel(float addedFuel)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		fuelFlame.Play();
		fuelFlameSFX.Play(((Component)this).transform.position);
		FloatItemData data = GetData(DataEntryKey.Fuel, SetupDefaultFuel);
		data.Value = Mathf.Min(data.Value + addedFuel, startingFuel);
		fuel = data.Value;
		item.SetUseRemainingPercentage(fuel / startingFuel);
	}

	public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
		if (stream.IsWriting)
		{
			stream.SendNext((object)fuel);
			return;
		}
		fuel = (float)stream.ReceiveNext();
		GetData(DataEntryKey.Fuel, SetupDefaultFuel).Value = fuel;
	}
}
