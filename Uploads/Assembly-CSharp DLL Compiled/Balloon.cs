using System.Collections;
using Photon.Pun;
using UnityEngine;

public class Balloon : ItemComponent
{
	public new Item item;

	public Renderer r;

	public Texture2D[] icons;

	public int colorIndex;

	public bool isBunch;

	public GameObject popParticle;

	public void Start()
	{
		((MonoBehaviour)this).StartCoroutine(InitColorYieldRoutine());
	}

	private void InitColor()
	{
		if (HasData(DataEntryKey.Color))
		{
			colorIndex = GetData<IntItemData>(DataEntryKey.Color).Value;
			SetColor(colorIndex);
		}
		else if (((MonoBehaviourPun)this).photonView.IsMine)
		{
			RandomizeColor();
			((MonoBehaviourPun)this).photonView.RPC("RPC_SyncColor", (RpcTarget)0, new object[1] { colorIndex });
		}
	}

	private void SetColor(int index)
	{
		r.sharedMaterial = Character.localCharacter.refs.balloons.balloonColors[colorIndex];
		item.UIData.icon = icons[colorIndex];
	}

	private void RandomizeColor()
	{
		Material[] balloonColors = Character.localCharacter.refs.balloons.balloonColors;
		colorIndex = Random.Range(0, balloonColors.Length);
		SetColor(colorIndex);
		GetData<IntItemData>(DataEntryKey.Color).Value = colorIndex;
	}

	[PunRPC]
	public void RPC_SyncColor(int colorIndex)
	{
		this.colorIndex = colorIndex;
		SetColor(this.colorIndex);
		GetData<IntItemData>(DataEntryKey.Color).Value = colorIndex;
	}

	public override void OnInstanceDataSet()
	{
		((MonoBehaviour)this).StartCoroutine(InitColorYieldRoutine());
	}

	private IEnumerator InitColorYieldRoutine()
	{
		while (!Object.op_Implicit((Object)(object)Character.localCharacter))
		{
			yield return null;
		}
		if (!isBunch)
		{
			InitColor();
		}
	}
}
