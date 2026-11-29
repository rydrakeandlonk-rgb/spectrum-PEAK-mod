using UnityEngine;
using UnityEngine.UI.ProceduralImage;

[ModifierID("Free")]
public class FreeModifier : ProceduralImageModifier
{
	[SerializeField]
	private Vector4 radius;

	public Vector4 Radius
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return radius;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			radius = value;
			_Graphic.SetVerticesDirty();
		}
	}

	public override Vector4 CalculateRadius(Rect imageRect)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return radius;
	}

	protected void OnValidate()
	{
		radius.x = Mathf.Max(0f, radius.x);
		radius.y = Mathf.Max(0f, radius.y);
		radius.z = Mathf.Max(0f, radius.z);
		radius.w = Mathf.Max(0f, radius.w);
	}
}
