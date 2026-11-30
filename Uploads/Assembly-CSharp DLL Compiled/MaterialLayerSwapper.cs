using UnityEngine;

public class MaterialLayerSwapper : MonoBehaviour
{
	public int targetMaterial;

	public Vector2Int layer;

	[ColorUsage(true, true)]
	public Color color;

	public float smooth;

	public float height;

	public Texture texture;

	public float triplanar;

	public float uv;

	public float flip;

	public Vector2 remap;

	[ColorUsage(true, true)]
	public Color color2;

	public float smooth2;

	public float height2;

	public Texture texture2;

	public float triplanar2;

	public float uv2;

	public float flip2;

	public Vector2 remap2;

	private void Swap()
	{
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		string text = "_Color" + layer.x.ToString("F0");
		string text2 = "_Smooth" + layer.x.ToString("F0");
		string text3 = "_Height" + layer.x.ToString("F0");
		string text4 = "_Texture" + layer.x.ToString("F0");
		string text5 = "_Triplanar" + layer.x.ToString("F0");
		string text6 = "_UV" + layer.x.ToString("F0");
		string text7 = "_Flip" + layer.x.ToString("F0");
		string text8 = "_Remap" + layer.x.ToString("F0");
		Material val = ((Component)this).GetComponentInChildren<Renderer>().sharedMaterials[targetMaterial];
		color = val.GetColor(text);
		smooth = val.GetFloat(text2);
		height = val.GetFloat(text3);
		texture = val.GetTexture(text4);
		triplanar = val.GetFloat(text5);
		uv = val.GetFloat(text6);
		flip = val.GetFloat(text7);
		remap = Vector4.op_Implicit(val.GetVector(text8));
		string text9 = "_Color" + layer.y.ToString("F0");
		string text10 = "_Smooth" + layer.y.ToString("F0");
		string text11 = "_Height" + layer.y.ToString("F0");
		string text12 = "_Texture" + layer.y.ToString("F0");
		string text13 = "_Triplanar" + layer.y.ToString("F0");
		string text14 = "_UV" + layer.y.ToString("F0");
		string text15 = "_Flip" + layer.y.ToString("F0");
		string text16 = "_Remap" + layer.y.ToString("F0");
		color2 = val.GetColor(text9);
		smooth2 = val.GetFloat(text10);
		height2 = val.GetFloat(text11);
		texture2 = val.GetTexture(text12);
		triplanar2 = val.GetFloat(text13);
		uv2 = val.GetFloat(text14);
		flip2 = val.GetFloat(text15);
		remap2 = Vector4.op_Implicit(val.GetVector(text16));
		val.SetColor(text9, color);
		val.SetFloat(text10, smooth);
		val.SetFloat(text11, height);
		val.SetTexture(text12, texture);
		val.SetFloat(text13, triplanar);
		val.SetFloat(text14, uv);
		val.SetFloat(text15, flip);
		val.SetVector(text16, Vector4.op_Implicit(remap));
		val.SetColor(text, color2);
		val.SetFloat(text2, smooth2);
		val.SetFloat(text3, height2);
		val.SetTexture(text4, texture2);
		val.SetFloat(text5, triplanar2);
		val.SetFloat(text6, uv2);
		val.SetFloat(text7, flip2);
		val.SetVector(text8, Vector4.op_Implicit(remap2));
	}
}
