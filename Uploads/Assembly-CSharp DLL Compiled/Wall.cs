using System.Collections.Generic;
using UnityEngine;

public class Wall : MonoBehaviour
{
	public Vector2Int gridSize;

	public float gridCellSize;

	public List<WallPiece> pieces = new List<WallPiece>();

	internal void WallInit()
	{
		pieces = new List<WallPiece>();
	}

	internal void AddPiece(WallPiece piece)
	{
		pieces.Add(piece);
	}

	private void OnDrawGizmos()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = new Color(1f, 1f, 1f, 0.1f);
		for (int i = 0; i < gridSize.x; i++)
		{
			for (int j = 0; j < gridSize.y; j++)
			{
				Gizmos.DrawWireCube(GetGridPos(i, j), new Vector3(gridCellSize, gridCellSize, 0.25f));
			}
		}
	}

	internal Vector3 GetGridPos(int x, int y)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		Vector2 val = (Vector2Int.op_Implicit(gridSize) - Vector2.one) * gridCellSize;
		Vector2 val2 = Vector2.op_Implicit(((Component)this).transform.position) - val * 0.5f;
		Vector2 val3 = Vector2.op_Implicit(((Component)this).transform.position) + val * 0.5f;
		float num = (float)x / ((float)gridSize.x - 1f);
		float num2 = (float)y / ((float)gridSize.y - 1f);
		return new Vector3(Mathf.Lerp(val2.x, val3.x, num), Mathf.Lerp(val2.y, val3.y, num2), ((Component)this).transform.position.z);
	}

	internal Vector3 SnapToPosition(Vector3 position)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		Vector2 val = (Vector2Int.op_Implicit(gridSize) - Vector2.one) * gridCellSize;
		Vector2 val2 = Vector2.op_Implicit(((Component)this).transform.position) - val * 0.5f;
		Vector2 val3 = Vector2.op_Implicit(((Component)this).transform.position) + val * 0.5f;
		float num = Mathf.InverseLerp(val2.x, val3.x, position.x);
		float num2 = Mathf.InverseLerp(val2.y, val3.y, position.y);
		int x = Mathf.RoundToInt(num * ((float)gridSize.x - 1f));
		int y = Mathf.RoundToInt(num2 * ((float)gridSize.y - 1f));
		return GetGridPos(x, y);
	}

	internal bool PieceFits(WallPiece piece, int x, int y)
	{
		foreach (WallPiece piece2 in pieces)
		{
			if (CollisionCheck(piece, x, y, piece2))
			{
				return false;
			}
		}
		return true;
	}

	private bool CollisionCheck(WallPiece newPiece, int newPosX, int newPosY, WallPiece existing)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < newPiece.dimention.x; i++)
		{
			for (int j = 0; j < newPiece.dimention.y; j++)
			{
				Vector2Int checkPos = new Vector2Int(newPosX + i, newPosY + j);
				if (CollisionCheckSpot(checkPos, existing))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool CollisionCheckSpot(Vector2Int checkPos, WallPiece existing)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < existing.dimention.x; i++)
		{
			for (int j = 0; j < existing.dimention.y; j++)
			{
				if (new Vector2Int(existing.wallPosition.x + i, existing.wallPosition.y + j) == checkPos)
				{
					return true;
				}
			}
		}
		return false;
	}
}
