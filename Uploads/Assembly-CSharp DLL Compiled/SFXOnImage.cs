using UnityEngine;
using UnityEngine.UI;

public class SFXOnImage : MonoBehaviour
{
	public RawImage image;

	private Texture tex;

	public SFX_Instance[] equipSound;

	private void Update()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)image.texture != (Object)(object)tex)
		{
			for (int i = 0; i < equipSound.Length; i++)
			{
				equipSound[i].Play();
			}
		}
		tex = image.texture;
	}
}
