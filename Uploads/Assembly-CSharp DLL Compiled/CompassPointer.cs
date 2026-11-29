using UnityEngine;

public class CompassPointer : MonoBehaviour
{
	public enum CompassType
	{
		Normal,
		Warp,
		Pirate
	}

	public CompassType compassType;

	public Transform needle;

	public float warpSpeed = 2f;

	public float speedMultiplier = 1f;

	private Item item;

	protected Vector3 heading;

	private Vector3 currentLuggageVector = Vector3.zero;

	private void Awake()
	{
		item = ((Component)this).GetComponentInParent<Item>();
	}

	private void Update()
	{
		UpdateHeading();
	}

	protected void UpdateHeading()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		switch (compassType)
		{
		case CompassType.Normal:
			heading = Vector3.forward;
			break;
		case CompassType.Warp:
			flag = false;
			needle.RotateAround(((Component)needle).transform.position, needle.right, warpSpeed * Time.deltaTime * speedMultiplier);
			break;
		case CompassType.Pirate:
			UpdateHeadingPirate();
			break;
		}
		if (flag)
		{
			Vector3 val = Vector3.ProjectOnPlane(heading, ((Component)this).transform.forward);
			heading = val.normalized;
			((Component)needle).transform.rotation = Quaternion.LookRotation(Vector3.Slerp(((Component)needle).transform.forward, heading, 10f * Time.deltaTime), ((Component)this).transform.up);
		}
	}

	protected void UpdateHeadingPirate()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		if (Luggage.ALL_LUGGAGE.Count == 0)
		{
			heading = Quaternion.Euler(0f, Time.time * warpSpeed, 0f) * Vector3.forward;
		}
		if (!item.inActiveList)
		{
			return;
		}
		float num = float.MaxValue;
		foreach (Luggage item in Luggage.ALL_LUGGAGE)
		{
			if (Vector3.Distance(item.Center(), ((Component)this).transform.position) < num && ((Component)item).transform.position.y > 0f)
			{
				num = Vector3.Distance(item.Center(), ((Component)this).transform.position);
				currentLuggageVector = item.Center() - ((Component)this).transform.position;
				currentLuggageVector.y = 0f;
			}
		}
		heading = currentLuggageVector.normalized;
	}

	public CompassPointer()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
	}
}
