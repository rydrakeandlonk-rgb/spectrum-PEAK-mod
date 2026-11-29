using UnityEngine;

public class ColorblindVariant : MonoBehaviour
{
	public Renderer rend;

	public Material colorblindMaterial;

	public int matIndex;

	private void Awake()
	{
		if (Object.op_Implicit((Object)(object)GUIManager.instance) && GUIManager.instance.colorblindness)
		{
			if (matIndex == 0)
			{
				rend.material = colorblindMaterial;
			}
			else
			{
				Material[] materials = rend.materials;
				materials[matIndex] = colorblindMaterial;
				rend.materials = materials;
			}
			Item item = default;
			if (((Component)this).TryGetComponent<Item>(ref item))
			{
				item.UIData.icon = item.UIData.altIcon;
			}
		}
	}
}
