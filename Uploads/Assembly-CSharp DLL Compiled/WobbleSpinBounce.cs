using UnityEngine;

public class WobbleSpinBounce : MonoBehaviour
{
	public Transform target;

	[Header("Rotate")]
	public Vector3 rotateSpeed;

	public Vector3 wobbleSpeed;

	public Vector3 wobbleAmount;

	[Header("Position")]
	public Vector3 bounceSize;

	public Vector3 bounceSpeed;

	private Vector3 startPos;

	private Vector3 startRot;

	public bool useLocalSpace;

	private void Start()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)target == (Object)null)
		{
			target = ((Component)this).transform;
		}
		if (useLocalSpace)
		{
			startPos = target.localPosition;
			startRot = ((Component)this).transform.localEulerAngles;
		}
		else
		{
			startPos = target.position;
			startRot = ((Component)this).transform.eulerAngles;
		}
	}

	private void Update()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		target.Rotate(rotateSpeed);
		if (bounceSize != Vector3.zero)
		{
			if (useLocalSpace)
			{
				((Component)target).transform.localPosition = startPos + new Vector3(Mathf.Sin(Time.time * bounceSpeed.x) * bounceSize.x, Mathf.Sin(Time.time * bounceSpeed.y) * bounceSize.y, Mathf.Sin(Time.time * bounceSpeed.z) * bounceSize.z);
			}
			else
			{
				((Component)target).transform.position = startPos + new Vector3(Mathf.Sin(Time.time * bounceSpeed.x) * bounceSize.x, Mathf.Sin(Time.time * bounceSpeed.y) * bounceSize.y, Mathf.Sin(Time.time * bounceSpeed.z) * bounceSize.z);
			}
		}
		if (wobbleAmount != Vector3.zero)
		{
			if (useLocalSpace)
			{
				((Component)target).transform.localEulerAngles = startRot + new Vector3(Mathf.Sin(Time.time * wobbleSpeed.x) * wobbleAmount.x, Mathf.Sin(Time.time * wobbleSpeed.y) * wobbleAmount.y, Mathf.Sin(Time.time * wobbleSpeed.z) * wobbleAmount.z);
			}
			else
			{
				((Component)target).transform.eulerAngles = startRot + new Vector3(Mathf.Sin(Time.time * wobbleSpeed.x) * wobbleAmount.x, Mathf.Sin(Time.time * wobbleSpeed.y) * wobbleAmount.y, Mathf.Sin(Time.time * wobbleSpeed.z) * wobbleAmount.z);
			}
		}
	}
}
