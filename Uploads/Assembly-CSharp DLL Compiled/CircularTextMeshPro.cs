using System;
using TMPro;
using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(TextMeshProUGUI))]
public class CircularTextMeshPro : MonoBehaviour
{
	private TextMeshProUGUI m_TextComponent;

	[SerializeField]
	[HideInInspector]
	private float m_radius = 10f;

	[Tooltip("The radius of the text circle arc")]
	public float Radius
	{
		get
		{
			return m_radius;
		}
		set
		{
			m_radius = value;
			OnCurvePropertyChanged();
		}
	}

	private void Awake()
	{
		m_TextComponent = ((Component)this).gameObject.GetComponent<TextMeshProUGUI>();
	}

	private void OnEnable()
	{
		((TMP_Text)m_TextComponent).OnPreRenderText += UpdateTextCurve;
		OnCurvePropertyChanged();
	}

	private void OnDisable()
	{
		((TMP_Text)m_TextComponent).OnPreRenderText -= UpdateTextCurve;
	}

	protected void OnCurvePropertyChanged()
	{
		UpdateTextCurve(((TMP_Text)m_TextComponent).textInfo);
		((TMP_Text)m_TextComponent).ForceMeshUpdate(false, false);
	}

	protected void UpdateTextCurve(TMP_TextInfo textInfo)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < textInfo.characterInfo.Length; i++)
		{
			if (textInfo.characterInfo[i].isVisible)
			{
				int vertexIndex = textInfo.characterInfo[i].vertexIndex;
				int materialReferenceIndex = textInfo.characterInfo[i].materialReferenceIndex;
				Vector3[] vertices = textInfo.meshInfo[materialReferenceIndex].vertices;
				Vector3 val = Vector2.op_Implicit(new Vector2((vertices[vertexIndex].x + vertices[vertexIndex + 2].x) / 2f, textInfo.characterInfo[i].baseLine));
				ref Vector3 reference = ref vertices[vertexIndex];
				reference += -val;
				ref Vector3 reference2 = ref vertices[vertexIndex + 1];
				reference2 += -val;
				ref Vector3 reference3 = ref vertices[vertexIndex + 2];
				reference3 += -val;
				ref Vector3 reference4 = ref vertices[vertexIndex + 3];
				reference4 += -val;
				Matrix4x4 val2 = ComputeTransformationMatrix(val, textInfo, i);
				vertices[vertexIndex] = val2.MultiplyPoint3x4(vertices[vertexIndex]);
				vertices[vertexIndex + 1] = val2.MultiplyPoint3x4(vertices[vertexIndex + 1]);
				vertices[vertexIndex + 2] = val2.MultiplyPoint3x4(vertices[vertexIndex + 2]);
				vertices[vertexIndex + 3] = val2.MultiplyPoint3x4(vertices[vertexIndex + 3]);
			}
		}
	}

	protected Matrix4x4 ComputeTransformationMatrix(Vector3 charMidBaselinePos, TMP_TextInfo textInfo, int charIdx)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		float num = m_radius + textInfo.lineInfo[textInfo.characterInfo[charIdx].lineNumber].baseline;
		float num2 = 2f * num * MathF.PI;
		float num3 = ((charMidBaselinePos.x / num2 - 0.5f) * 360f + 90f) * (MathF.PI / 180f);
		float num4 = Mathf.Cos(num3);
		float num5 = Mathf.Sin(num3);
		Vector2 val = new Vector2(num4 * num, (0f - num5) * num);
		float num6 = (0f - Mathf.Atan2(num5, num4)) * 57.29578f - 90f;
		return Matrix4x4.TRS(new Vector3(val.x, val.y, 0f), Quaternion.AngleAxis(num6, Vector3.forward), Vector3.one);
	}
}
