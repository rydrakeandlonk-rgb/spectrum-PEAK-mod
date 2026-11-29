using UnityEngine;

namespace Peak.Math;

public static class VectorExtensions
{
	public static bool NearZero(this Vector3 self)
	{
		return self.sqrMagnitude <= 0.0001f;
	}
}
