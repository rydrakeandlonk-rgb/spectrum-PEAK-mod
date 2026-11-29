using System;
using UnityEngine.Events;

namespace UnityEngine.UI.ProceduralImage;

[ExecuteInEditMode]
[AddComponentMenu("UI/Procedural Image")]
public class ProceduralImage : Image
{
	[SerializeField]
	private float borderWidth;

	private ProceduralImageModifier modifier;

	private static Material materialInstance;

	[SerializeField]
	private float falloffDistance = 1f;

	private static Material DefaultProceduralImageMaterial
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Expected Obj, but got Unknown
			if ((Object)(object)materialInstance == (Object)null)
			{
				materialInstance = new Material(Shader.Find("UI/Procedural UI Image"));
			}
			return materialInstance;
		}
		set
		{
			materialInstance = value;
		}
	}

	public float BorderWidth
	{
		get
		{
			return borderWidth;
		}
		set
		{
			borderWidth = value;
			((Graphic)this).SetVerticesDirty();
		}
	}

	public float FalloffDistance
	{
		get
		{
			return falloffDistance;
		}
		set
		{
			falloffDistance = value;
			((Graphic)this).SetVerticesDirty();
		}
	}

	protected ProceduralImageModifier Modifier
	{
		get
		{
			if ((Object)(object)modifier == (Object)null)
			{
				modifier = ((Component)this).GetComponent<ProceduralImageModifier>();
				if ((Object)(object)modifier == (Object)null)
				{
					ModifierType = typeof(FreeModifier);
				}
			}
			return modifier;
		}
		set
		{
			modifier = value;
		}
	}

	public Type ModifierType
	{
		get
		{
			return ((object)Modifier).GetType();
		}
		set
		{
			if ((Object)(object)modifier != (Object)null && ((object)modifier).GetType() != value)
			{
				if ((Object)(object)((Component)this).GetComponent<ProceduralImageModifier>() != (Object)null)
				{
					Object.DestroyImmediate((Object)(object)((Component)this).GetComponent<ProceduralImageModifier>());
				}
				((Component)this).gameObject.AddComponent(value);
				Modifier = ((Component)this).GetComponent<ProceduralImageModifier>();
				((Graphic)this).SetAllDirty();
			}
			else if ((Object)(object)modifier == (Object)null)
			{
				((Component)this).gameObject.AddComponent(value);
				Modifier = ((Component)this).GetComponent<ProceduralImageModifier>();
				((Graphic)this).SetAllDirty();
			}
		}
	}

	public override Material material
	{
		get
		{
			if ((Object)(object)((Graphic)this).m_Material == (Object)null)
			{
				return DefaultProceduralImageMaterial;
			}
			return ((Image)this).material;
		}
		set
		{
			((Image)this).material = value;
		}
	}

	protected override void OnEnable()
	{
		((Image)this).OnEnable();
		Init();
	}

	protected override void OnDisable()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		((Image)this).OnDisable();
		((Graphic)this).m_OnDirtyVertsCallback = (UnityAction)Delegate.Remove((Delegate?)(object)((Graphic)this).m_OnDirtyVertsCallback, (Delegate?)new UnityAction(OnVerticesDirty));
	}

	private void Init()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		FixTexCoordsInCanvas();
		((Graphic)this).m_OnDirtyVertsCallback = (UnityAction)Delegate.Combine((Delegate?)(object)((Graphic)this).m_OnDirtyVertsCallback, (Delegate?)new UnityAction(OnVerticesDirty));
		((Image)this).preserveAspect = false;
		((Graphic)this).material = null;
		if ((Object)(object)((Image)this).sprite == (Object)null)
		{
			((Image)this).sprite = EmptySprite.Get();
		}
	}

	protected void OnVerticesDirty()
	{
		if ((Object)(object)((Image)this).sprite == (Object)null)
		{
			((Image)this).sprite = EmptySprite.Get();
		}
	}

	protected void FixTexCoordsInCanvas()
	{
		Canvas componentInParent = ((Component)this).GetComponentInParent<Canvas>();
		if ((Object)(object)componentInParent != (Object)null)
		{
			FixTexCoordsInCanvas(componentInParent);
		}
	}

	protected void FixTexCoordsInCanvas(Canvas c)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		c.additionalShaderChannels = (AdditionalCanvasShaderChannels)(c.additionalShaderChannels | 7);
	}

	private Vector4 FixRadius(Vector4 vec)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		Rect rect = ((Graphic)this).rectTransform.rect;
		vec = new Vector4(Mathf.Max(vec.x, 0f), Mathf.Max(vec.y, 0f), Mathf.Max(vec.z, 0f), Mathf.Max(vec.w, 0f));
		float num = Mathf.Min(Mathf.Min(Mathf.Min(Mathf.Min(rect.width / (vec.x + vec.y), rect.width / (vec.z + vec.w)), rect.height / (vec.x + vec.w)), rect.height / (vec.z + vec.y)), 1f);
		return vec * num;
	}

	protected override void OnPopulateMesh(VertexHelper toFill)
	{
		((Image)this).OnPopulateMesh(toFill);
		EncodeAllInfoIntoVertices(toFill, CalculateInfo());
	}

	protected override void OnTransformParentChanged()
	{
		((MaskableGraphic)this).OnTransformParentChanged();
		FixTexCoordsInCanvas();
	}

	private ProceduralImageInfo CalculateInfo()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		Rect pixelAdjustedRect = ((Graphic)this).GetPixelAdjustedRect();
		float pixelSize = 1f / Mathf.Max(0f, falloffDistance);
		Vector4 val = FixRadius(Modifier.CalculateRadius(pixelAdjustedRect));
		float num = Mathf.Min(pixelAdjustedRect.width, pixelAdjustedRect.height);
		return new ProceduralImageInfo(pixelAdjustedRect.width + falloffDistance, pixelAdjustedRect.height + falloffDistance, falloffDistance, pixelSize, val / num, borderWidth / num * 2f);
	}

	private void EncodeAllInfoIntoVertices(VertexHelper vh, ProceduralImageInfo info)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		UIVertex val = default;
		Vector2 val2 = new Vector2(info.width, info.height);
		Vector2 val3 = new Vector2(EncodeFloats_0_1_16_16(info.radius.x, info.radius.y), EncodeFloats_0_1_16_16(info.radius.z, info.radius.w));
		Vector2 val4 = new Vector2((info.borderWidth == 0f) ? 1f : Mathf.Clamp01(info.borderWidth), info.pixelSize);
		for (int i = 0; i < vh.currentVertCount; i++)
		{
			vh.PopulateUIVertex(ref val, i);
			ref Vector3 position = ref val.position;
			position += (Vector4.op_Implicit(val.uv0) - new Vector3(0.5f, 0.5f)) * info.fallOffDistance;
			val.uv1 = Vector4.op_Implicit(val2);
			val.uv2 = Vector4.op_Implicit(val3);
			val.uv3 = Vector4.op_Implicit(val4);
			vh.SetUIVertex(val, i);
		}
	}

	private float EncodeFloats_0_1_16_16(float a, float b)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		Vector2 val = new Vector2(1f, 1f / 65535f);
		return Vector2.Dot(new Vector2(Mathf.Floor(a * 65534f) / 65535f, Mathf.Floor(b * 65534f) / 65535f), val);
	}
}
