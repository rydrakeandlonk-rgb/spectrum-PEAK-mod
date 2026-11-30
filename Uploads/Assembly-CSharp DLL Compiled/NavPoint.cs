using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(1000)]
public class NavPoint : MonoBehaviour
{
	public List<NavPoint> connections = new List<NavPoint>();

	internal NavPoint GetNext(Vector3 targetDirection)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		List<NavPoint> list = new List<NavPoint>();
		foreach (NavPoint connection in connections)
		{
			if (HelperFunctions.FlatAngle(targetDirection, ((Component)connection).transform.position - ((Component)this).transform.position) < 90f)
			{
				list.Add(connection);
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		return list[Random.Range(0, list.Count)];
	}

	internal void MirrorConnections()
	{
		foreach (NavPoint connection in connections)
		{
			if (!connection.connections.Contains(this))
			{
				connection.connections.Add(this);
			}
		}
	}

	private void OnDrawGizmosSelected()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.red;
		foreach (NavPoint connection in connections)
		{
			Gizmos.DrawLine(((Component)this).transform.position + Vector3.up * 0.1f, ((Component)connection).transform.position + Vector3.up * 0.1f);
		}
	}
}
