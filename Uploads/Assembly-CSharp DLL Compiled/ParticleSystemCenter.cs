using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class ParticleSystemCenter : MonoBehaviour
{
	private static readonly int Center = Shader.PropertyToID("_Center");

	private Vector3 pos;

	public Material material;

	private ParticleSystemRenderer psr;

	private void Update()
	{
		setPosition();
	}

	public void setPosition()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)psr == (Object)null)
		{
			psr = ((Component)this).GetComponent<ParticleSystemRenderer>();
			material = ((Renderer)psr).material;
		}
		pos = ((Component)this).transform.position;
		material.SetVector(Center, Vector4.op_Implicit(pos));
	}
}
