using UnityEngine;

namespace Peak;

public class CinematicScreenShake : MonoBehaviour
{
	public Transform returnPoint;

	public float shake;

	private float smoothing = 5f;

	private void Update()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).transform.Translate(Vector3.right * Random.Range(0f - shake, shake) * Time.deltaTime);
		((Component)this).transform.Translate(Vector3.forward * Random.Range(0f - shake, shake) * Time.deltaTime);
		((Component)this).transform.Translate(Vector3.up * Random.Range(0f - shake, shake) * Time.deltaTime);
		((Component)this).transform.position = Vector3.Lerp(((Component)this).transform.position, returnPoint.position, smoothing * 2f * Time.deltaTime);
		shake = Mathf.Lerp(shake, 0f, smoothing * Time.deltaTime);
	}

	private void OnEnable()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		shake = 0f;
		((Component)this).transform.position = returnPoint.position;
	}

	private void OnAwake()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		shake = 0f;
		((Component)this).transform.position = returnPoint.position;
	}
}
