using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_Rope : MonoBehaviour
{
	public RectTransform rope;

	public float maxRopeLength = 40f;

	public float ropeLength = 40f;

	public float ropeLengthOffset;

	public float ropeLengthMult = 20f;

	public float ropeLengthAlphaMult;

	public Image[] ropeImages;

	private const string M = "m";

	private const string FT = "ft";

	public TextMeshProUGUI ropeLengthText;

	private int segments;

	public Transform ropeEnd;

	public Image ropeEndImage;

	public float ropeSpinA = 2f;

	public float ropeSpinB = 3f;

	public float ropeEndOffset;

	private void OnEnable()
	{
		segments = 1;
		ropeLength = 1f;
	}

	private void Update()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		ropeLength = Mathf.Lerp(ropeLength, (float)segments, Time.deltaTime * 5f);
		float num = (Mathf.Max(ropeLength, 0f) + ropeLengthOffset) * ropeLengthMult;
		rope.sizeDelta = new Vector2(num, rope.sizeDelta.y);
		for (int i = 0; i < ropeImages.Length; i++)
		{
			((Graphic)ropeImages[i]).color = new Color(((Graphic)ropeImages[i]).color.r, ((Graphic)ropeImages[i]).color.g, ((Graphic)ropeImages[i]).color.b, num * ropeLengthAlphaMult - Mathf.Floor(num * ropeLengthAlphaMult) + 0.01f);
		}
		bool flag = false;
		for (int j = 0; j < 3; j++)
		{
			ropeImages[j].fillAmount = ropeSpinA - (ropeLength * ropeSpinB / maxRopeLength - (float)j);
			if (ropeImages[j].fillAmount > 0f && !flag)
			{
				flag = true;
				ropeEnd.position = ((Component)ropeImages[j]).transform.position;
				ropeEnd.eulerAngles = ((Component)ropeImages[j]).transform.eulerAngles + new Vector3(0f, 0f, ropeImages[j].fillAmount * 360f + ropeEndOffset);
				((Graphic)ropeEndImage).color = new Color(((Graphic)ropeImages[j]).color.r, ((Graphic)ropeImages[j]).color.g, ((Graphic)ropeImages[j]).color.b, 1f);
			}
		}
		string text = "m";
		int num2 = Mathf.RoundToInt(ropeLength * 100f * 0.25f);
		((TMP_Text)ropeLengthText).text = num2 / 100 + "." + num2 % 100 + text;
	}

	public void UpdateRope(int newSegments)
	{
		segments = newSegments;
	}
}
