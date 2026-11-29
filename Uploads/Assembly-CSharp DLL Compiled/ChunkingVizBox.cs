using UnityEngine;

public class ChunkingVizBox : MonoBehaviour
{
	public GameObject[] objects;

	private bool m_lastState = true;

	private void OnDrawGizmosSelected()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireCube(((Component)this).transform.position, ((Component)this).transform.localScale);
	}

	private void LateUpdate()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = ((Component)MainCamera.instance).transform.position;
		Bounds val = new Bounds(((Component)this).transform.position, ((Component)this).transform.localScale);
		bool flag = val.Contains(position);
		if (m_lastState != flag)
		{
			GameObject[] array = objects;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(flag);
			}
		}
		m_lastState = flag;
	}
}
