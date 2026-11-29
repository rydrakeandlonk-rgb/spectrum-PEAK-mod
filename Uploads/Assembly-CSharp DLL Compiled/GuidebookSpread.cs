using TMPro;
using UnityEngine;

public class GuidebookSpread : MonoBehaviour
{
	public TextMeshProUGUI pageNumberLeft;

	public TextMeshProUGUI pageNumberRight;

	public RectTransform pageLeftTransform;

	public RectTransform pageRightTransform;

	public float page1AlignmentLeft;

	public float page1AlignmentRight;

	public float page1AlignmentTop;

	public float page1AlignmentBottom;

	internal void SetPageLeft(RectTransform prefab)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)pageLeftTransform != (Object)null)
		{
			Object.DestroyImmediate((Object)(object)((Component)pageLeftTransform).gameObject);
		}
		pageLeftTransform = Object.Instantiate<RectTransform>(prefab, ((Component)this).transform);
		pageLeftTransform.offsetMax = new Vector2(0f - page1AlignmentRight, 0f - page1AlignmentTop);
		pageLeftTransform.offsetMin = new Vector2(page1AlignmentLeft, page1AlignmentBottom);
	}

	internal void SetPageRight(RectTransform prefab)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)pageRightTransform != (Object)null)
		{
			Object.DestroyImmediate((Object)(object)((Component)pageRightTransform).gameObject);
		}
		pageRightTransform = Object.Instantiate<RectTransform>(prefab, ((Component)this).transform);
		pageRightTransform.offsetMax = new Vector2(0f - page1AlignmentLeft, 0f - page1AlignmentTop);
		pageRightTransform.offsetMin = new Vector2(page1AlignmentRight, page1AlignmentTop);
	}

	internal void ClearContents()
	{
		for (int num = ((Component)this).transform.childCount - 1; num >= 0; num--)
		{
			Object.DestroyImmediate((Object)(object)((Component)((Component)this).transform.GetChild(num)).gameObject);
		}
	}
}
