using UnityEngine;

public class Rotate : MonoBehaviour
{
	public Transform tf;

	public Vector3 rotation;

	private void Update()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		((Component)tf).transform.Rotate(rotation * Time.deltaTime);
	}
}
