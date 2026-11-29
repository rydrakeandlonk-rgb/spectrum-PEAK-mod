using UnityEngine;

[ExecuteInEditMode]
public class LineTest : MonoBehaviour
{
	public LineRenderer lr;

	public Transform start;

	public Transform end;

	private void Update()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		lr.SetPosition(0, start.position);
		lr.SetPosition(1, end.position);
	}
}
