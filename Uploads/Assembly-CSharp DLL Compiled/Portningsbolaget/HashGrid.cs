using System;
using System.Collections.Generic;
using UnityEngine;

namespace Portningsbolaget;

[DefaultExecutionOrder(998)]
public class HashGrid : MonoBehaviour
{
	private class GridCell
	{
		public List<HashGridObject> Objects = new List<HashGridObject>();
	}

	[SerializeField]
	private int m_filterID;

	[SerializeField]
	private bool m_searchForObjects;

	[SerializeField]
	private Vector3 m_gridSize = new Vector3(200f, 200f, 200f);

	[SerializeField]
	private Vector3 m_gridOffset = new Vector3(0f, 0f, 0f);

	[SerializeField]
	private Vector3Int m_cellCount = new Vector3Int(4, 4, 4);

	[SerializeField]
	private Vector3Int m_cellCheckLength = new Vector3Int(1, 1, 1);

	[SerializeField]
	private HashGridObject[] m_objects = Array.Empty<HashGridObject>();

	private Bounds m_bounds;

	private Vector3 m_gridCenter = Vector3.zero;

	private Vector3 m_cellSize = Vector3.zero;

	private Vector3 m_lastCell = Vector3.one;

	private Vector3Int m_checkMin = Vector3Int.zero;

	private Vector3Int m_checkMax = Vector3Int.zero;

	private Dictionary<Vector3, GridCell> m_cells;

	public static List<HashGrid> Instances { get; private set; } = new List<HashGrid>();

	public Vector3 CurrentCell
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return m_lastCell;
		}
	}

	public bool InGrid(HashGridObject obj)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (obj.FilterID == m_filterID)
		{
			return m_bounds.Contains(obj.transform.position);
		}
		return false;
	}

	public void Add(HashGridObject obj)
	{
	}

	public void Remove(HashGridObject obj)
	{
	}

	public void UpdateCells(Vector3 position)
	{
	}

	private void UpdateCells(Vector3 coord, bool active)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = coord;
		for (int i = m_checkMin.x; i < m_checkMax.x; i++)
		{
			val.x = coord.x + (float)i * m_cellSize.x;
			for (int j = m_checkMin.y; j < m_checkMax.y; j++)
			{
				val.y = coord.y + (float)j * m_cellSize.y;
				for (int k = m_checkMin.z; k < m_checkMax.z; k++)
				{
					val.z = coord.z + (float)k * m_cellSize.z;
					val = SnapToGrid(val);
					if (m_cells.TryGetValue(val, out var value))
					{
						List<HashGridObject> objects = value.Objects;
						for (int l = 0; l < objects.Count; l++)
						{
							objects[l].Activate(active);
						}
					}
				}
			}
		}
	}

	public Vector3 SnapToGrid(Vector3 position)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		return new Vector3(Mathf.Round(position.x / m_cellSize.x) * m_cellSize.x, Mathf.Round(position.y / m_cellSize.y) * m_cellSize.y, Mathf.Round(position.z / m_cellSize.z) * m_cellSize.z);
	}

	public HashGrid()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
	}
}
