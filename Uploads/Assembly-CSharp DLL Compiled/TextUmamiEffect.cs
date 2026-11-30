using UnityEngine;

public class TextUmamiEffect : DialogueEffect
{
	public bool abs;

	public float amplitude = 0.2f;

	public float period = 0.5f;

	public float offset = 0.1f;

	public float charOffset = 10f;

	public Gradient colorGradient;

	public virtual float colorSpeedMult => 1f;

	public override void UpdateCharacter(int index)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		float num = offset * (float)index;
		float num2 = Mathf.Sin((Time.time + num) / period);
		float num3 = 1f + num2 * amplitude;
		Vector3 val = Vector3.one * num3;
		DTanimator.SetCharScale(index, val);
		DTanimator.SetCharOffset(index, Vector3.up * num3 * charOffset);
		float num4 = (Mathf.Sin((Time.time + num) / (period / colorSpeedMult)) + 1f) * 0.5f;
		DTanimator.SetCharColor(index, Color32.op_Implicit(colorGradient.Evaluate(num4)));
	}
}
