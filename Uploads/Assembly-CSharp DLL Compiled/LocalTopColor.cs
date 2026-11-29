using UnityEngine;

public class LocalTopColor : MonoBehaviour
{
	public MeshRenderer renderer;

	private void Start()
	{
		setTopVector();
	}

	private void setTopVector()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		MaterialPropertyBlock val = new MaterialPropertyBlock();
		Vector3 val2 = ((Component)this).transform.InverseTransformDirection(Vector3.up);
		val.SetVector("_LocalTopDirection", Vector4.op_Implicit(val2));
		((Renderer)renderer).SetPropertyBlock(val);
	}
}
