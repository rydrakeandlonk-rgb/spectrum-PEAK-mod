using UnityEngine;

public class DebugFogPoints : MonoBehaviour
{
	public Transform fogPoint;

	public Renderer fogRenderer;

	private void Start()
	{
	}

	private void Update()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		fogRenderer.material.SetVector("_FogCenter", Vector4.op_Implicit(fogPoint.position));
	}
}
