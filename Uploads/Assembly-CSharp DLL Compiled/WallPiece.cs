using UnityEngine;

public class WallPiece : MonoBehaviour
{
	public Vector2Int dimention = Vector2Int.one;

	internal Vector2Int wallPosition;

	public void SnapToGrid()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).transform.position = ((Component)this).GetComponentInParent<Wall>().SnapToPosition(((Component)this).transform.position);
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public WallPiece()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
	}
}
