using UnityEngine;

[ExecuteAlways]
public class BezierRenderer : MonoBehaviour
{
	private LineRenderer lineRenderer;

	public int positionCount = 200;

	public Transform point1;

	public Transform point2;

	public Transform point3;

	public Transform point4;

	private void Start()
	{
		lineRenderer = ((Component)this).GetComponent<LineRenderer>();
	}

	private void LateUpdate()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		DrawCubicBezierCurve(point1.position, point2.position, point3.position, point4.position);
	}

	private void DrawCubicBezierCurve(Vector3 point1, Vector3 point2, Vector3 point3, Vector3 point4)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		lineRenderer.positionCount = 200;
		float num = 0f;
		Vector3 val = new Vector3(0f, 0f, 0f);
		for (int i = 0; i < lineRenderer.positionCount; i++)
		{
			val = point1 * (-1f * Mathf.Pow(num, 3f) + 3f * Mathf.Pow(num, 2f) - 3f * num + 1f) + point2 * (3f * Mathf.Pow(num, 3f) - 6f * Mathf.Pow(num, 2f) + 3f * num) + point3 * (-3f * Mathf.Pow(num, 3f) + 3f * Mathf.Pow(num, 2f)) + point4 * Mathf.Pow(num, 3f);
			lineRenderer.SetPosition(i, val);
			num += 1f / (float)lineRenderer.positionCount;
		}
	}
}
