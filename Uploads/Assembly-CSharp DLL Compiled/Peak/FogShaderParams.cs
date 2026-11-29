using UnityEngine;

namespace Peak;

public class FogShaderParams : MonoBehaviour
{
	private MeshRenderer mr;

	public Texture fogTexture;

	private void Start()
	{
		setFogTexture();
	}

	public void setFogTexture()
	{
		Shader.SetGlobalTexture("FogTexture", fogTexture);
	}

	private void Update()
	{
	}
}
