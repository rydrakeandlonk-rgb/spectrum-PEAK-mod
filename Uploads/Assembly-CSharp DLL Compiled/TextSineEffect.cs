using UnityEngine;

public class TextSineEffect : DialogueEffect
{
	public bool abs;

	public float amplitude = 3f;

	public float period = 0.15f;

	public float offset = 0.1f;

	public override void UpdateCharacter(int index)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		float num = offset * (float)index;
		Vector3 val = Vector3.up * (Mathf.Sin((Time.time + num) / period) * amplitude);
		if (abs)
		{
			val = new Vector3(val.x, Mathf.Abs(val.y), val.z);
		}
		DTanimator.SetCharOffset(index, val);
	}
}
