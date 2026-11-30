using UnityEngine;

public class RotationTest : MonoBehaviour
{
	public Transform refVector;

	private void Update()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).transform.Rotate(refVector.up, Time.deltaTime * 90f, (Space)0);
	}
}
