using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
[RequireComponent(typeof(GridLayoutGroup))]
public class DynamicGridCellSizer : MonoBehaviour
{
	public RectTransform gridRectTransform;

	public int iconCount;

	public int maxIconsPerRow = 8;

	private GridLayoutGroup grid;

	private int childCount = -1;

	private void Awake()
	{
		grid = ((Component)this).GetComponent<GridLayoutGroup>();
	}

	private void Update()
	{
		if (((Component)this).transform.childCount != childCount)
		{
			childCount = ((Component)this).transform.childCount;
			ResizeCells();
		}
	}

	public void ResizeCells()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		iconCount = ((Component)grid).transform.childCount;
		Rect rect = gridRectTransform.rect;
		float width = rect.width;
		rect = gridRectTransform.rect;
		float height = rect.height;
		int num = Mathf.Max(1, Mathf.CeilToInt((float)iconCount / (float)maxIconsPerRow));
		int num2 = Mathf.CeilToInt((float)iconCount / (float)num);
		float num3 = (width - (float)((LayoutGroup)grid).padding.left - (float)((LayoutGroup)grid).padding.right - grid.spacing.x * (float)(num2 - 1)) / (float)num2;
		float num4 = (height - (float)((LayoutGroup)grid).padding.top - (float)((LayoutGroup)grid).padding.bottom - grid.spacing.y * (float)(num - 1)) / (float)num;
		float num5 = Mathf.Min(num3, num4);
		grid.cellSize = new Vector2(num5, num5);
	}
}
