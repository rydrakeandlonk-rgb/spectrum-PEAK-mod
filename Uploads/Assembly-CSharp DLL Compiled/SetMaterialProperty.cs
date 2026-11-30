using UnityEngine;

public class SetMaterialProperty : MonoBehaviour
{
	public string propertyName;

	public float propertyValue;

	public void Go()
	{
		SetVal(propertyValue);
	}

	public void SetVal(float val)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		Renderer component = ((Component)this).GetComponent<Renderer>();
		MaterialPropertyBlock val2 = new MaterialPropertyBlock();
		component.GetPropertyBlock(val2);
		val2.SetFloat(propertyName, val);
		component.SetPropertyBlock(val2);
	}
}
