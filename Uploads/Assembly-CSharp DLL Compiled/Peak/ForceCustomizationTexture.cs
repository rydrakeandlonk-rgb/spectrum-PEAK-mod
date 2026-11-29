using UnityEngine;

namespace Peak;

[ExecuteAlways]
public class ForceCustomizationTexture : MonoBehaviour
{
	public Renderer renderer;

	public Texture texture;

	private Texture oldTexture;

	private void Awake()
	{
		renderer = ((Component)this).GetComponent<Renderer>();
		SetTexture();
	}

	private void Update()
	{
		if ((Object)(object)oldTexture != (Object)(object)texture || !Application.isPlaying)
		{
			SetTexture();
		}
		oldTexture = texture;
	}

	private void SetTexture()
	{
		if (!((Object)(object)texture == (Object)null))
		{
			renderer.material.SetTexture(CharacterCustomization.MainTex, texture);
		}
	}
}
