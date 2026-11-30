using UnityEngine;

[ExecuteAlways]
public class SillyGrabber : MonoBehaviour
{
	public float distance = 1f;

	public float mult = 1f;

	public float clawMult = 1f;

	public AnimationCurve lengthToWidth;

	public Transform grabberArm;

	public Transform grabberClaw;

	public Transform grabberClaw2;

	private void Update()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		grabberArm.localScale = new Vector3(distance * mult, 1f, lengthToWidth.Evaluate(distance));
		grabberClaw.localScale = new Vector3(clawMult / distance, 1f, 1f / lengthToWidth.Evaluate(distance));
		grabberClaw2.localScale = new Vector3(clawMult / distance, 1f, 1f / lengthToWidth.Evaluate(distance));
		grabberClaw.localPosition = new Vector3(-22.3f, 0f, (0f - distance) * 0.1f);
		grabberClaw2.localPosition = new Vector3(-22.3f, 0f, distance * 0.1f);
	}
}
