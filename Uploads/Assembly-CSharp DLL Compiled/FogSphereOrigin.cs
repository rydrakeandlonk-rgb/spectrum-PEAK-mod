using UnityEngine;

public class FogSphereOrigin : MonoBehaviour
{
	public float size = 650f;

	public float moveOnHeight;

	public float moveOnForward;

	public bool disableFog;

	public void OnDrawGizmosSelected()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.blue;
		Gizmos.DrawCube(new Vector3(0f, moveOnHeight, moveOnForward), new Vector3(200f, 200f, 2f));
		Gizmos.color = Color.green;
		Gizmos.DrawCube(new Vector3(0f, moveOnHeight, moveOnForward), new Vector3(200f, 2f, 1000f));
	}
}
