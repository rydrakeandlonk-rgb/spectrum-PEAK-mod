using UnityEngine;

public class SetRockColors : MonoBehaviour
{
	public Color topColor;

	[ColorUsage(false, true)]
	public Color tint;

	public Material[] matsToEdit;

	private void Start()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Material[] array = matsToEdit;
		foreach (Material obj in array)
		{
			obj.SetColor("_TopColor", topColor);
			obj.SetColor("_Tint", tint);
		}
	}
}
