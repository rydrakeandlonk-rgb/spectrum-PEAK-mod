using Photon.Pun;
using UnityEngine;

public class ItemScaleSyncer : ItemComponent
{
	private bool _isInitialized;

	[SerializeField]
	private bool _applyDirectlyToMeshAndCollider;

	public float currentScale = 1f;

	private float previousScale;

	public override void Awake()
	{
		base.Awake();
		item.forceScale = false;
	}

	public void Start()
	{
		InitScale();
	}

	public void InitScale()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (!_isInitialized)
		{
			_isInitialized = true;
			if (item.HasData(DataEntryKey.Scale) && item.data.TryGetDataEntry<FloatItemData>(DataEntryKey.Scale, out var value))
			{
				currentScale = value.Value;
				ApplyScale(currentScale);
			}
			else
			{
				currentScale = ((Component)this).transform.localScale.x;
			}
			previousScale = currentScale;
		}
	}

	private void ApplyScale(float scale)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		Vector3 localScale = scale * Vector3.one;
		if (_applyDirectlyToMeshAndCollider)
		{
			((Component)item.mainRenderer).transform.localScale = localScale;
			((Component)item.colliders[0]).transform.localScale = localScale;
		}
		else
		{
			item.transform.localScale = localScale;
		}
	}

	public override void OnInstanceDataSet()
	{
	}

	public void Update()
	{
		if (((MonoBehaviourPun)this).photonView.IsMine && Mathf.Abs(currentScale - previousScale) > 0.01f)
		{
			OnScaleChanged();
		}
		float scale = ((item.itemState == ItemState.InBackpack) ? (currentScale * 0.5f) : currentScale);
		ApplyScale(scale);
	}

	private void OnScaleChanged()
	{
		if (((MonoBehaviourPun)this).photonView.IsMine)
		{
			((MonoBehaviourPun)this).photonView.RPC("RPC_SyncScale", (RpcTarget)0, new object[1] { currentScale });
			previousScale = currentScale;
		}
	}

	[PunRPC]
	private void RPC_SyncScale(float scale)
	{
		if (item.HasData(DataEntryKey.Scale) && item.data.TryGetDataEntry<FloatItemData>(DataEntryKey.Scale, out var value))
		{
			value.Value = currentScale;
		}
		else
		{
			item.data.RegisterEntry(DataEntryKey.Scale, new FloatItemData
			{
				Value = currentScale
			});
		}
		currentScale = scale;
	}
}
