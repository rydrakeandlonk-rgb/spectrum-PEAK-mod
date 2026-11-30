using UnityEngine;

public class WallPieceSpawner : MonoBehaviour
{
	public WallPiece[] pieces;

	private Transform root;

	private Wall wall;

	private void Go()
	{
		wall = ((Component)this).GetComponent<Wall>();
		wall.WallInit();
		root = ((Component)this).transform.Find("Pieces");
		Clear();
		for (int i = 0; i < 50; i++)
		{
			DoSpawns();
		}
	}

	private void DoSpawns()
	{
		for (int i = 0; i < wall.gridSize.x; i++)
		{
			for (int j = 0; j < wall.gridSize.y; j++)
			{
				WallPiece randomPiece = GetRandomPiece();
				if (wall.PieceFits(randomPiece, i, j))
				{
					SpawnPiece(randomPiece, i, j);
				}
			}
		}
	}

	private void SpawnPiece(WallPiece piece, int x, int y)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		WallPiece component = HelperFunctions.SpawnPrefab(((Component)piece).gameObject, wall.GetGridPos(x, y), Quaternion.identity, root).GetComponent<WallPiece>();
		component.wallPosition = new Vector2Int(x, y);
		wall.AddPiece(component);
	}

	private WallPiece GetRandomPiece()
	{
		return pieces[Random.Range(0, pieces.Length)];
	}

	private void Clear()
	{
		root = ((Component)this).transform.Find("Pieces");
		for (int num = root.childCount - 1; num >= 0; num--)
		{
			Object.DestroyImmediate((Object)(object)((Component)root.GetChild(num)).gameObject);
		}
	}
}
