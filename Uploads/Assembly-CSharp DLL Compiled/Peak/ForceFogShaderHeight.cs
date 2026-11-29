using UnityEngine;

namespace Peak;

public class ForceFogShaderHeight : MonoBehaviour
{
	public enum FogTypes
	{
		Gloom,
		Regular,
		Spirit
	}

	public FogTypes fogType;

	private void Update()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if ((int)MapHandler.CurrentSegmentNumber >= 3 && (fogType != FogTypes.Spirit || VoidBiome.VoidBiomeActive))
		{
			Shader.SetGlobalFloat("HeightFogHeight", ((Component)this).transform.position.y);
			switch (fogType)
			{
			}
		}
	}
}
