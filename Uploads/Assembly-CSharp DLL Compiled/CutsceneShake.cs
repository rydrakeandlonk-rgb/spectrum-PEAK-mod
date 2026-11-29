using UnityEngine;

public class CutsceneShake : MonoBehaviour
{
	public Transform follow;

	public float smooth = 0.5f;

	public float shake;

	private void Update()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).transform.position = Vector3.Lerp(((Component)this).transform.position, follow.position, smooth * Time.deltaTime);
		((Component)this).transform.Translate(Vector3.right * (Random.Range(0f - shake, shake) * Time.deltaTime));
		((Component)this).transform.Translate(Vector3.up * (Random.Range(0f - shake, shake) * Time.deltaTime));
		((Component)this).transform.Translate(Vector3.forward * (Random.Range(0f - shake, shake) * Time.deltaTime));
	}
}
