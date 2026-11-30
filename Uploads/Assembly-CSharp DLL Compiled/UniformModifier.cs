using UnityEngine;
using UnityEngine.UI.ProceduralImage;

[ModifierID("Uniform")]
public class UniformModifier : ProceduralImageModifier
{
	[SerializeField]
	private float radius;

	public float Radius
	{
		get
		{
			return radius;
		}
		set
		{
			radius = value;
			_Graphic.SetVerticesDirty();
		}
	}

	public override Vector4 CalculateRadius(Rect imageRect)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		float num = radius;
		return new Vector4(num, num, num, num);
	}
}
