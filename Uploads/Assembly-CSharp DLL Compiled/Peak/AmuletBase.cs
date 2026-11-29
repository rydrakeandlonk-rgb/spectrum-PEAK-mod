using Photon.Pun;
using UnityEngine;
using Zorro.Core;

namespace Peak;

public class AmuletBase : ItemComponent, IPunObservable
{
	public bool startActive;

	public int amuletIndex = -1;

	public Color UIColor;

	public ParticleSystem activationParticles;

	public ParticleSystem _activationParticles2;

	public SFX_Instance activateSFX;

	public SFX_Instance deactivateSFX;

	public GameObject amuletLoop;

	public bool oneWayUse => true;

	private void Update()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (item.itemState == ItemState.Held && Object.op_Implicit((Object)(object)holderCharacter))
		{
			bool flag = holderCharacter.data.petrifyAmount < 100;
			item.overrideUsability = (item.overrideUsability = Optionable<bool>.Some(flag));
		}
	}

	protected void Start()
	{
		BoolItemData data = item.GetData(DataEntryKey.PowerEnabled, () => new BoolItemData
		{
			Value = startActive
		});
		UpdateGemVisuals(data.Value, prewarm: true);
		GetData(DataEntryKey.Color, SetDefaultColor);
	}

	private ColorItemData SetDefaultColor()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return new ColorItemData
		{
			Value = UIColor
		};
	}

	public void SetGemActive(bool active)
	{
		BoolItemData data = item.GetData(DataEntryKey.PowerEnabled, () => new BoolItemData
		{
			Value = startActive
		});
		if (data.Value != active)
		{
			data.Value = active;
			if (((MonoBehaviourPun)this).photonView.IsMine)
			{
				((MonoBehaviourPun)this).photonView.RPC("RPC_GemActiveChanged", (RpcTarget)0, new object[1] { active });
			}
		}
		UpdateGemVisuals(active);
	}

	public bool ToggleGem()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (item.data.TryGetDataEntry<BoolItemData>(DataEntryKey.PowerEnabled, out var value))
		{
			if (oneWayUse)
			{
				value.Value = true;
				activateSFX.Play(((Component)this).transform.position);
			}
			else
			{
				value.Value = !value.Value;
				if (value.Value)
				{
					activateSFX.Play(((Component)this).transform.position);
				}
				else
				{
					deactivateSFX.Play(((Component)this).transform.position);
				}
			}
			if (((MonoBehaviourPun)this).photonView.IsMine)
			{
				((MonoBehaviourPun)this).photonView.RPC("RPC_GemActiveChanged", (RpcTarget)0, new object[1] { value.Value });
			}
			UpdateGemVisuals(value.Value);
		}
		return value.Value;
	}

	protected void UpdateGemVisuals(bool active, bool prewarm = false)
	{
		if (!oneWayUse)
		{
			OnGemVisualsUpdated(active, prewarm);
		}
	}

	protected virtual void OnGemVisualsUpdated(bool active, bool prewarm = false)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (Object.op_Implicit((Object)(object)amuletLoop))
		{
			amuletLoop.SetActive(active);
		}
		if (active)
		{
			if (Object.op_Implicit((Object)(object)activationParticles))
			{
				MainModule main = activationParticles.main;
				main.prewarm = prewarm;
				MainModule main2 = _activationParticles2.main;
				main2.prewarm = prewarm;
				activationParticles.Play();
			}
		}
		else if (Object.op_Implicit((Object)(object)activationParticles))
		{
			activationParticles.Stop(true, (ParticleSystemStopBehavior)1);
		}
	}

	protected virtual void OnGemActiveChanged(bool active)
	{
		if (oneWayUse && Object.op_Implicit((Object)(object)activationParticles))
		{
			activationParticles.Play();
		}
	}

	[PunRPC]
	protected void RPC_GemActiveChanged(bool active)
	{
		OnGemActiveChanged(active);
		UpdateGemVisuals(active);
	}

	public override void OnInstanceDataSet()
	{
		BoolItemData data = item.GetData(DataEntryKey.PowerEnabled, () => new BoolItemData
		{
			Value = startActive
		});
		SetGemActive(data.Value);
	}

	public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
		if (stream.IsWriting)
		{
			BoolItemData data = item.GetData(DataEntryKey.PowerEnabled, () => new BoolItemData
			{
				Value = startActive
			});
			stream.SendNext((object)data.Value);
		}
		else
		{
			bool gemActive = (bool)stream.ReceiveNext();
			SetGemActive(gemActive);
		}
	}
}
