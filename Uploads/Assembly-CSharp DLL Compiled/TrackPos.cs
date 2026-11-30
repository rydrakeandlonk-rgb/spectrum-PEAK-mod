using UnityEngine;

public class TrackPos : MonoBehaviour
{
	public Transform trackTransform;

	private Vector3 startPos;

	private Quaternion startRot;

	public bool trackPos;

	public bool trackRot;

	private void Start()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		startPos = ((Component)this).transform.position;
		startRot = ((Component)this).transform.rotation;
	}

	private void Update()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (trackPos)
		{
			((Component)this).transform.position = trackTransform.position + startPos;
		}
		if (trackRot)
		{
			((Component)this).transform.rotation = trackTransform.rotation * startRot;
		}
	}
}
