using UnityEngine;
using Zorro.Core;

public class ClimbingSpikeComponent : ItemComponent
{
	public GameObject hammeredVersionPrefab;

	public GameObject climbingSpikePreviewPrefab;

	public float climbingSpikeStartDistance;

	public float climbingSpikePreviewDisableDistance;

	public float climbingSpikeStartDistanceGrounded;

	public float climbingSpikePreviewDisableDistanceGrounded;

	public override void OnInstanceDataSet()
	{
	}

	private void Start()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		item.overrideUsability = Optionable<bool>.Some(false);
	}
}
