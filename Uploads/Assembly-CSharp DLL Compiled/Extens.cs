using UnityEngine;

public static class Extens
{
	public static Vector3 EulerRescaled(this Quaternion quaternion)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		Vector3 eulerAngles = quaternion.eulerAngles;
		return new Vector3(Mathf.Repeat(eulerAngles.x + 180f, 360f) - 180f, Mathf.Repeat(eulerAngles.y + 180f, 360f) - 180f, Mathf.Repeat(eulerAngles.z + 180f, 360f) - 180f);
	}

	public static Quaternion Inverse(this Quaternion quaterion)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return Quaternion.Inverse(quaterion);
	}
}
