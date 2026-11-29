using UnityEngine;
using UnityEngine.Rendering;

public class LocalPlayerRenderer : MonoBehaviour
{
	public ShadowCastingMode renderMode;

	private void Start()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Character componentInParent = ((Component)this).GetComponentInParent<Character>();
		if (Object.op_Implicit((Object)(object)componentInParent) && componentInParent.IsLocal)
		{
			((Renderer)((Component)this).GetComponent<MeshRenderer>()).shadowCastingMode = renderMode;
		}
	}
}
