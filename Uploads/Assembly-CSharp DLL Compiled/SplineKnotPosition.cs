using UnityEngine;
using UnityEngine.Splines;

public class SplineKnotPosition : MonoBehaviour
{
	public SplineContainer splineContainer;

	public int knotIndex;

	public float f;

	private void Start()
	{
		if ((Object)(object)splineContainer == (Object)null || splineContainer.Splines.Count == 0)
		{
			Debug.LogError((object)"SplineContainer is missing or empty.");
			return;
		}
		_ = splineContainer.Splines[0];
		float normalizedInterpolation = SplineUtility.GetNormalizedInterpolation<Spline>(splineContainer.Spline, f, (PathIndexUnit)2);
		Debug.Log((object)$"Knot {knotIndex} is at {normalizedInterpolation * 100f}% along the spline.");
	}
}
